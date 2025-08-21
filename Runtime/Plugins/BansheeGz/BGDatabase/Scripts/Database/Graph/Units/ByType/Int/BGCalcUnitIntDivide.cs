/*
<copyright file="BGCalcUnitIntDivide.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// int DIVIDE function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/int/Int divide")]
    public class BGCalcUnitIntDivide : BGCalcUnitIntABInt
    {
        public const int Code = 17;
        
        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A / B";

        /// <inheritdoc />
        protected override int Operation(int a, int b) => a / b;
    }
}