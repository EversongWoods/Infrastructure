/*
<copyright file="BGCalcUnitLongMultiply.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// long MULTIPLY function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/Long multiply")]
    public class BGCalcUnitLongMultiply : BGCalcUnitLongABLong
    {
        public const int Code = 153;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A * B";

        /// <inheritdoc />
        protected override long Operation(long a, long b) => a * b;
    }
}