/*
<copyright file="BGCalcUnitLongLessOrEqual.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// long less or equal unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/_Comparisons/Long less or equal")]
    public class BGCalcUnitLongLessOrEqual : BGCalcUnitLongABBool
    {
        public const int Code = 147;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A <= B";

        /// <inheritdoc />
        protected override bool Operation(long a, long b) => a <= b;
    }
}