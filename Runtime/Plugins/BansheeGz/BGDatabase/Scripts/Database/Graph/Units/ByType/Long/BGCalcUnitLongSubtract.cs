/*
<copyright file="BGCalcUnitLongSubtract.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// long SUBTRACT function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/Long subtract")]
    public class BGCalcUnitLongSubtract : BGCalcUnitLongABLong
    {
        public const int Code = 151;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A - B";

        /// <inheritdoc />
        protected override long Operation(long a, long b) => a - b;
    }
}