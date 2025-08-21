/*
<copyright file="BGCalcUnitLongAbs.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// long ABS function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/Long Abs")]
    public class BGCalcUnitLongAbs : BGCalcUnitLongALong
    {
        public const int Code = 152;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "Abs(A)";

        /// <inheritdoc />
        protected override long Operation(long a) => Math.Abs(a);
    }
}