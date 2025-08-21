/*
<copyright file="BGCalcUnitFloatConstantPi.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// PI constant
    /// </summary>
    [BGCalcUnitDefinition("By type/float/_Constants/PI")]
    public class BGCalcUnitFloatConstantPi : BGCalcUnitFloatConstant
    {
        public const int Code = 43;
        
        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "PI";

        /// <inheritdoc />
        protected override float Operation() => Mathf.PI;
    }
}