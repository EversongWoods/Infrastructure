/*
<copyright file="BGCalcUnitDateTimeAdd.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    [BGCalcUnitDefinition("By type/dateTime/DateTime Add")]
    public class BGCalcUnitDateTimeAdd : BGCalcUnit
    {
        public const int Code = 160;

        public static readonly byte FieldVarId = 1;

        private BGCalcValueInput a;
        private BGCalcValueInput b;
        private BGCalcValueInput c;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <summary>
        /// source value
        /// </summary>
        public BGCalcUnitSourceEnum Field
        {
            get
            {
                var calcVar = GetVar(FieldVarId);
                return (BGCalcUnitSourceEnum)calcVar.Value;
            }
            set
            {
                if (Field == value) return;
                GetVar(FieldVarId).Value = value;
            }
        }

        /// <inheritdoc />
        public override void Definition()
        {
            a = ValueInput(BGCalcTypeCodeRegistry.DateTime, "A", "a");
            b = ValueInput(BGCalcTypeCodeRegistry.Int, "B", "b");
            c = ValueInput(new BGCalcTypeCodeEnum(typeof(DateTimeFieldEnum)), "field", "c");
            ValueOutput(BGCalcTypeCodeRegistry.DateTime, "A+B", "r", GetValue);
        }


        private object GetValue(BGCalcFlowI flow)
        {
            var date = flow.GetValue<DateTime>(a);
            var valueToAdd = flow.GetValue<int>(b);

            var type = (DateTimeFieldEnum)flow.GetValue<Enum>(c);
            switch (type)
            {
                case DateTimeFieldEnum.Year: return date.AddYears(valueToAdd);
                case DateTimeFieldEnum.Month: return date.AddMonths(valueToAdd);
                case DateTimeFieldEnum.Day: return date.AddDays(valueToAdd);
                case DateTimeFieldEnum.Hour: return date.AddHours(valueToAdd);
                case DateTimeFieldEnum.Minute: return date.AddMinutes(valueToAdd);
                case DateTimeFieldEnum.Second: return date.AddSeconds(valueToAdd);
                case DateTimeFieldEnum.Millisecond: return date.AddMilliseconds(valueToAdd);
                default:
                    throw new ArgumentOutOfRangeException("unknown field type");
            }
        }

        public enum DateTimeFieldEnum
        {
            Year,
            Month,
            Day,
            Hour,
            Minute,
            Second,
            Millisecond,
        }
    }
}