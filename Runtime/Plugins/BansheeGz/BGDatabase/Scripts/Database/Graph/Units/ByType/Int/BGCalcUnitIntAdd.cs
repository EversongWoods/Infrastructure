/*
<copyright file="BGCalcUnitIntAdd.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// int ADD function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/int/Int add")]
    public class BGCalcUnitIntAdd : BGCalcUnitIntABInt
    {
        public const int Code = 12;
        
        /// <inheritdoc />
        public override ushort TypeCode => Code;
        
        /// <inheritdoc />
        protected override string OutputLabel => "A + B";

        /// <inheritdoc />
        protected override int Operation(int a, int b) => a + b;
    }
}