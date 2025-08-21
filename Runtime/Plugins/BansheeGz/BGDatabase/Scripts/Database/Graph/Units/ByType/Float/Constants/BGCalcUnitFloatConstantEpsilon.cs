/*
<copyright file="BGCalcUnitFloatConstantEpsilon.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Epsilon constant
    /// </summary>
    [BGCalcUnitDefinition("By type/float/_Constants/Epsilon constant")]
    public class BGCalcUnitFloatConstantEpsilon : BGCalcUnitFloatConstant
    {
        public const int Code = 46;
        
        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "Epsilon";

        /// <inheritdoc />
        protected override float Operation() => Mathf.Epsilon;
    }
}