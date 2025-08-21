/*
<copyright file="BGCalcUnitLongDivide.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// long DIVIDE function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/Long divide")]
    public class BGCalcUnitLongDivide : BGCalcUnitLongABLong
    {
        public const int Code = 154;
        
        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A / B";

        /// <inheritdoc />
        protected override long Operation(long a, long b) => a / b;
    }
}