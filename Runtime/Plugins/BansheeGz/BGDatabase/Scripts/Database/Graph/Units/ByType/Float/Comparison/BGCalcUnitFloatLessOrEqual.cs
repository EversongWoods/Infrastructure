/*
<copyright file="BGCalcUnitFloatLessOrEqual.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// less or equal float unit
    /// </summary>
    [BGCalcUnitDefinition("By type/float/_Comparisons/Float less or equal")]
    public class BGCalcUnitFloatLessOrEqual : BGCalcUnitFloatABBool
    {
        public const int Code = 20;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A <= B";

        /// <inheritdoc />
        protected override bool Operation(float a, float b) => a <= b;
    }
}