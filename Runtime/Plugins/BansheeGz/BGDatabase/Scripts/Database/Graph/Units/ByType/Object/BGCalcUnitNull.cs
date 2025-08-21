/*
<copyright file="BGCalcUnitNull.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// null literal unit
    /// </summary>
    [BGCalcUnitDefinition("By type/object/null literal")]
    public class BGCalcUnitNull : BGCalcUnit
    {
        public const int Code = 51;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        public override void Definition() => ValueOutput(BGCalcTypeCodeRegistry.Object, "null", "r", flow => null);
    }
}