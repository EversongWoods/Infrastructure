/*
<copyright file="BGCalcUnitLongMin.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// long MIN function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/Long min")]
    public class BGCalcUnitLongMin : BGCalcUnitLongABLong
    {
        public const int Code = 158;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "MIN(A,B)";

        /// <inheritdoc />
        protected override long Operation(long a, long b) => Math.Min(a, b);
    }
}