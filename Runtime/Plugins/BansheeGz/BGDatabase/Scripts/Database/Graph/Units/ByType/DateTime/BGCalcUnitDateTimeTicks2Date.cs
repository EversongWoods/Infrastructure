/*
<copyright file="BGCalcUnitDateTimeTicks2Date.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    [BGCalcUnitDefinition("By type/dateTime/DateTime From ticks")]
    public class BGCalcUnitDateTimeTicks2Date : BGCalcUnit
    {
        
        public const int Code = 164;

        /// <inheritdoc />
        public override ushort TypeCode => Code;
        
        public override void Definition()
        {
            var input = ValueInput(BGCalcTypeCodeRegistry.Long, "Ticks", "a");
            ValueOutput(BGCalcTypeCodeRegistry.DateTime, "Result", "r", flow => new DateTime(flow.GetValue<long>(input)));
        }
    }
}