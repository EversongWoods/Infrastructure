/*
<copyright file="BGCalcUnitDateTimeDate2Ticks.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    [BGCalcUnitDefinition("By type/dateTime/DateTime To ticks")]
    public class BGCalcUnitDateTimeDate2Ticks : BGCalcUnit
    {
        
        public const int Code = 163;

        /// <inheritdoc />
        public override ushort TypeCode => Code;
        
        public override void Definition()
        {
            var input = ValueInput(BGCalcTypeCodeRegistry.DateTime, "Value", "a");
            ValueOutput(BGCalcTypeCodeRegistry.Long, "Ticks", "r", flow => flow.GetValue<DateTime>(input).Ticks);
        }
    }
}