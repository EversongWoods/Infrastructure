/*
<copyright file="BGCalcUnitDateTimeConstruct.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;

namespace Origine.BGDatabase
{
    [BGCalcUnitDefinition("By type/dateTime/DateTime Construct")]
    public class BGCalcUnitDateTimeConstruct : BGCalcUnit
    {
        private BGCalcValueInput year;
        private BGCalcValueInput month;
        private BGCalcValueInput day;
        private BGCalcValueInput hours;
        private BGCalcValueInput minutes;
        private BGCalcValueInput seconds;
        private BGCalcValueInput milliseconds;

        public const int Code = 161;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        public override void Definition()
        {
            year = ValueInput(BGCalcTypeCodeRegistry.Short, "Year", "a");
            month = ValueInput(BGCalcTypeCodeRegistry.Byte, "Month", "b");
            day = ValueInput(BGCalcTypeCodeRegistry.Byte, "Day", "c");
            hours = ValueInput(BGCalcTypeCodeRegistry.Byte, "Hours", "d");
            minutes = ValueInput(BGCalcTypeCodeRegistry.Byte, "Minutes", "e");
            seconds = ValueInput(BGCalcTypeCodeRegistry.Byte, "Seconds", "f");
            milliseconds = ValueInput(BGCalcTypeCodeRegistry.Int, "Milliseconds", "g");

            ValueOutput(BGCalcTypeCodeRegistry.DateTime, "R", "r", GetDatetime);
        }

        private DateTime GetDatetime(BGCalcFlowI flow)
        {
            return new DateTime(
                flow.GetValue<short>(year),
                flow.GetValue<byte>(month),
                flow.GetValue<byte>(day),
                flow.GetValue<byte>(hours),
                flow.GetValue<byte>(minutes),
                flow.GetValue<byte>(seconds),
                flow.GetValue<int>(milliseconds)
            );
        }
    }
}