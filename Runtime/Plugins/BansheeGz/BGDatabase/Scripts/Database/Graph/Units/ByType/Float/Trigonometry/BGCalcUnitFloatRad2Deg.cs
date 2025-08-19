/*
<copyright file="BGCalcUnitFloatRad2Deg.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Rad2Deg unit
    /// </summary>
    [BGCalcUnitDefinition("By type/float/_Trigonometry/Rad2Deg")]
    public class BGCalcUnitFloatRad2Deg : BGCalcUnitFloatAFloat
    {
        public const int Code = 42;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "Rad2Deg(A)";

        /// <inheritdoc />
        protected override float Operation(float a) => Mathf.Rad2Deg * a;
    }
}