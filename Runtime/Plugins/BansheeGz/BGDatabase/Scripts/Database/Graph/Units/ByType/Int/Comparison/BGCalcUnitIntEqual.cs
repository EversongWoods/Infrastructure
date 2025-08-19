/*
<copyright file="BGCalcUnitIntEqual.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// int equal unit
    /// </summary>
    [BGCalcUnitDefinition("By type/int/_Comparisons/Int equal")]
    public class BGCalcUnitIntEqual : BGCalcUnitIntABBool
    {
        public const int Code = 89;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A = B";

        /// <inheritdoc />
        protected override bool Operation(int a, int b) => a == b;
    }
}