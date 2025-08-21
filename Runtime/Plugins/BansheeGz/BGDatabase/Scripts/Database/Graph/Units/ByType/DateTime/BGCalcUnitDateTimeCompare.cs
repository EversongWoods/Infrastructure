/*
<copyright file="BGCalcUnitDateTimeCompare.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    [BGCalcUnitDefinition("By type/dateTime/DateTime Compare")]
    public class BGCalcUnitDateTimeCompare : BGCalcUnit
    {
        public const int Code = 165;

        public static readonly byte OperatorVarId = 1;

        private BGCalcValueInput a;
        private BGCalcValueInput b;
        private BGCalcValueInput c;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <summary>
        /// source value
        /// </summary>
        public CompareOperatorEnum Field
        {
            get
            {
                var calcVar = GetVar(OperatorVarId);
                return (CompareOperatorEnum)calcVar.Value;
            }
            set
            {
                if (Field == value) return;
                GetVar(OperatorVarId).Value = value;
            }
        }

        /// <inheritdoc />
        public override void Definition()
        {
            a = ValueInput(BGCalcTypeCodeRegistry.DateTime, "A", "a");
            b = ValueInput(BGCalcTypeCodeRegistry.DateTime, "B", "b");
            c = ValueInput(new BGCalcTypeCodeEnum(typeof(CompareOperatorEnum)), "op", "c");
            ValueOutput(BGCalcTypeCodeRegistry.Bool, "A op B", "r", GetValue);
        }


        private object GetValue(BGCalcFlowI flow)
        {
            var date1 = flow.GetValue<DateTime>(a);
            var date2 = flow.GetValue<DateTime>(b);

            var op = (CompareOperatorEnum)flow.GetValue<Enum>(c);
            switch (op)
            {
                case CompareOperatorEnum.Equal: return date1 == date2;
                case CompareOperatorEnum.NotEqual: return date1 != date2;
                case CompareOperatorEnum.Greater: return date1 > date2;
                case CompareOperatorEnum.GreaterOrEqual: return date1 >= date2;
                case CompareOperatorEnum.Less: return date1 < date2;
                case CompareOperatorEnum.LessOrEqual: return date1 <= date2;
                default:
                    throw new ArgumentOutOfRangeException("op");
            }
        }

        public enum CompareOperatorEnum
        {
            Equal,
            NotEqual,
            Greater,
            GreaterOrEqual,
            Less,
            LessOrEqual,
        }
    }
}