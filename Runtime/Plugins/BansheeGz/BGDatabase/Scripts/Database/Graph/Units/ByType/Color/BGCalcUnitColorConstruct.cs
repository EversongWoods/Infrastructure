/*
<copyright file="BGCalcUnitColorConstruct.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using UnityEngine;

namespace Origine.BGDatabase
{
    [BGCalcUnitDefinition("By type/color/color construct")]
    public class BGCalcUnitColorConstruct : BGCalcUnit
    {
        private BGCalcValueInput r;
        private BGCalcValueInput g;
        private BGCalcValueInput b;
        private BGCalcValueInput a;

        public const int Code = 143;

        /// <inheritdoc />
        public override ushort TypeCode => Code;

        /// <inheritdoc />
        public override void Definition()
        {
            r = ValueInput(BGCalcTypeCodeRegistry.Float, "R", "r");
            g = ValueInput(BGCalcTypeCodeRegistry.Float, "G", "g");
            b = ValueInput(BGCalcTypeCodeRegistry.Float, "B", "b");
            a = ValueInput(BGCalcTypeCodeRegistry.Float, "A", "a");
            ValueOutput(BGCalcTypeCodeRegistry.Color, "C", "c", GetColor);
        }

        private Color GetColor(BGCalcFlowI flow) => new Color(
            flow.GetValue<float>(r), flow.GetValue<float>(g),
            flow.GetValue<float>(b), flow.GetValue<float>(a)
        );
    }
}