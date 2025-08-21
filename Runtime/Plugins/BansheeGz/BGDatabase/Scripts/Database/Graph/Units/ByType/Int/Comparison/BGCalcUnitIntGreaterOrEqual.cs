/*
<copyright file="BGCalcUnitIntGreaterOrEqual.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// int greater or equal unit
    /// </summary>
    [BGCalcUnitDefinition("By type/int/_Comparisons/Int greater or equal")]
    public class BGCalcUnitIntGreaterOrEqual : BGCalcUnitIntABBool
    {
        public const int Code = 11;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A >= B";

        /// <inheritdoc />
        protected override bool Operation(int a, int b) => a >= b;
    }
}