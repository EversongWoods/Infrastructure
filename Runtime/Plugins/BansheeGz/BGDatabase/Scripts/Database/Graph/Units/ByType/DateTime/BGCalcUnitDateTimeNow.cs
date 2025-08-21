using System;

namespace Origine.BGDatabase
{
    [BGCalcUnitDefinition("By type/dateTime/DateTime Now")]
    public class BGCalcUnitDateTimeNow : BGCalcUnit
    {
        public const int Code = 166;

        /// <inheritdoc />
        public override ushort TypeCode => Code;
        
        public override void Definition() => ValueOutput(BGCalcTypeCodeRegistry.DateTime, "Now", "r", flow => DateTime.Now);
    }
}