/*
<copyright file="BGCalcUnitDateTimeDeconstruct.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;

namespace Origine.BGDatabase
{
    [BGCalcUnitDefinition("By type/dateTime/DateTime Deconstruct")]
    public class BGCalcUnitDateTimeDeconstruct : BGCalcUnit
    {
        private BGCalcValueInput i;
        public const int Code = 162;

        /// <inheritdoc />  
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        public override void Definition()
        {
            i = ValueInput(BGCalcTypeCodeRegistry.DateTime, "Value", "a");
            ValueOutput(BGCalcTypeCodeRegistry.Short, "Year", "b", GetYear);
            ValueOutput(BGCalcTypeCodeRegistry.Byte, "Month", "c", GetMonth);
            ValueOutput(BGCalcTypeCodeRegistry.Byte, "Day", "d", GetDay);
            ValueOutput(BGCalcTypeCodeRegistry.Byte, "Hour", "e", GetHour);
            ValueOutput(BGCalcTypeCodeRegistry.Byte, "Minute", "f", GetMinute);
            ValueOutput(BGCalcTypeCodeRegistry.Byte, "Second", "g", GetSecond);
            ValueOutput(BGCalcTypeCodeRegistry.Int, "Millisecond", "h", GetMillisecond);
        }

        private short GetYear(BGCalcFlowI flow) => (short)flow.GetValue<DateTime>(i).Year;
        private byte GetMonth(BGCalcFlowI flow) => (byte)flow.GetValue<DateTime>(i).Month;
        private byte GetDay(BGCalcFlowI flow) => (byte)flow.GetValue<DateTime>(i).Day;
        private byte GetHour(BGCalcFlowI flow) => (byte)flow.GetValue<DateTime>(i).Hour;
        private byte GetMinute(BGCalcFlowI flow) => (byte)flow.GetValue<DateTime>(i).Minute;
        private byte GetSecond(BGCalcFlowI flow) => (byte)flow.GetValue<DateTime>(i).Second;
        private int GetMillisecond(BGCalcFlowI flow) => flow.GetValue<DateTime>(i).Millisecond;
    }
}