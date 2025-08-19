/*
<copyright file="BGCalcUnitFloatSin.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// sin unit
    /// </summary>
    [BGCalcUnitDefinition("By type/float/_Trigonometry/Sin")]
    public class BGCalcUnitFloatSin : BGCalcUnitFloatAFloat
    {
        public const int Code = 34;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "Sin(A)";

        /// <inheritdoc />
        protected override float Operation(float a) => Mathf.Sin(a);
    }
}