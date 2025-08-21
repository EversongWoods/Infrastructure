/*
<copyright file="BGCalcUnitLongGreater.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// long greater unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/_Comparisons/Long greater")]
    public class BGCalcUnitLongGreater : BGCalcUnitLongABBool
    {
        public const int Code = 148;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A > B";

        /// <inheritdoc />
        protected override bool Operation(long a, long b) => a > b;
    }
}