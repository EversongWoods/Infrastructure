/*
<copyright file="BGCalcUnitColorDeconstruct.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using UnityEngine;

namespace Origine.BGDatabase
{
    [BGCalcUnitDefinition("By type/color/color deconstruct")]
    public class BGCalcUnitColorDeconstruct : BGCalcUnit
    {
        private BGCalcValueInput i;
        public const int Code = 144;
        
        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        public override void Definition()
        {
            i = ValueInput(BGCalcTypeCodeRegistry.Color, "C", "c");
            ValueOutput(BGCalcTypeCodeRegistry.Float, "r", "r", GetR);
            ValueOutput(BGCalcTypeCodeRegistry.Float, "g", "g", GetG);
            ValueOutput(BGCalcTypeCodeRegistry.Float, "b", "b", GetB);
            ValueOutput(BGCalcTypeCodeRegistry.Float, "a", "a", GetA);
        }

        private float GetR(BGCalcFlowI flow) => flow.GetValue<Color>(i).r;
        private float GetG(BGCalcFlowI flow) => flow.GetValue<Color>(i).g;
        private float GetB(BGCalcFlowI flow) => flow.GetValue<Color>(i).b;
        private float GetA(BGCalcFlowI flow) => flow.GetValue<Color>(i).a;
    }
}