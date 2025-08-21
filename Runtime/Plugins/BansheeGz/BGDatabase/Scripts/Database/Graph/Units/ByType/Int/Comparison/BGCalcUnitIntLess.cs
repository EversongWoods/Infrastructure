/*
<copyright file="BGCalcUnitIntLess.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// int less unit
    /// </summary>
    [BGCalcUnitDefinition("By type/int/_Comparisons/Int less")]
    public class BGCalcUnitIntLess : BGCalcUnitIntABBool
    {
        public const int Code = 8;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A < B";

        /// <inheritdoc />
        protected override bool Operation(int a, int b) => a < b;
    }
}