/*
<copyright file="BGCalcUnitLongAdd.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// long ADD function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/long/Long add")]
    public class BGCalcUnitLongAdd : BGCalcUnitLongABLong
    {
        public const int Code = 150;
        
        /// <inheritdoc />
        public override ushort TypeCode => Code;
        
        /// <inheritdoc />
        protected override string OutputLabel => "A + B";

        /// <inheritdoc />
        protected override long Operation(long a, long b) => a + b;
    }
}