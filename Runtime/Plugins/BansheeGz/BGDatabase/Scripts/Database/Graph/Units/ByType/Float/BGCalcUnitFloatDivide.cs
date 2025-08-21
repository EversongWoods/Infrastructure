/*
<copyright file="BGCalcUnitFloatDivide.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// divide float unit
    /// </summary>
    [BGCalcUnitDefinition("By type/float/Float divide")]
    public class BGCalcUnitFloatDivide : BGCalcUnitFloatABFloat
    {
        public const int Code = 27;

        /// <inheritdoc /> 
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "A / B";

        /// <inheritdoc />
        protected override float Operation(float a, float b) => a / b;
    }
}