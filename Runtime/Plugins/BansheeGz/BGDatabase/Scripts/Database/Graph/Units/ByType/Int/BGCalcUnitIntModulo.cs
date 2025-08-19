/*
<copyright file="BGCalcUnitIntModulo.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// int MODULO function unit
    /// </summary>
    [BGCalcUnitDefinition("By type/int/Int modulo")]
    public class BGCalcUnitIntModulo : BGCalcUnitIntABInt
    {
        public const int Code = 18;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A % B";

        /// <inheritdoc />
        protected override int Operation(int a, int b) => a % b;
    }
}