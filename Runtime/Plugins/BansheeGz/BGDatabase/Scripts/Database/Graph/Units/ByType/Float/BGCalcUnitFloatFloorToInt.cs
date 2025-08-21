/*
<copyright file="BGCalcUnitFloatFloorToInt.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// float floor to int unit
    /// </summary>
    [BGCalcUnitDefinition("By type/float/Floor to int")]
    public class BGCalcUnitFloatFloorToInt : BGCalcUnitFloatAInt
    {
        public const int Code = 32;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        protected override string OutputLabel => "FloorToInt(A)";

        /// <inheritdoc />
        protected override int Operation(float a) => Mathf.FloorToInt(a);
    }
}