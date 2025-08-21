/*
<copyright file="BGCalcUnitLongModulo.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// long MODULO function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/Long modulo")]
    public class BGCalcUnitLongModulo : BGCalcUnitLongABLong
    {
        public const int Code = 155;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A % B";

        /// <inheritdoc />
        protected override long Operation(long a, long b) => a % b;
    }
}