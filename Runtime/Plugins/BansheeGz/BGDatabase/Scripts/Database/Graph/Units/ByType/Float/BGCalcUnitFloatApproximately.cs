/*
<copyright file="BGCalcUnitFloatApproximately.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// approximate float value unit
    /// </summary>
    [BGCalcUnitDefinition("By type/float/Approximately")]
    public class BGCalcUnitFloatApproximate : BGCalcUnitFloatABBool
    {
        public const int Code = 33;
        
        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "Approximately(A, B)";

        /// <inheritdoc />
        protected override bool Operation(float a, float b) => Mathf.Approximately(a, b);
    }
}