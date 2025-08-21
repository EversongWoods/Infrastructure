/*
<copyright file="BGCalcUnitLongMax.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// long MAX function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/Long max")]
    public class BGCalcUnitLongMax : BGCalcUnitLongABLong
    {
        public const int Code = 159;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "MAX(A,B)";

        /// <inheritdoc />
        protected override long Operation(long a, long b) => Math.Max(a, b);
    }
}