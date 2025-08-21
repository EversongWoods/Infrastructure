/*
<copyright file="BGCalcNodeViewLiteral.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcNodeViewLiteral : BGCalcNodeView
    {
        private readonly VisualElement defaultValueControl;
        protected override string Title => Unit.Title;

        // public BGCalcUnitLiteral UnitConstant => (BGCalcUnitLiteral)Unit;

        public BGCalcNodeViewLiteral(BGCalcGraphView graph, BGCalcUnitLiteral unit) : base(graph, unit)
        {
            // defaultValueControl = BGCalcTypeCodeControlFactory.Create(unit.ConstantTypeCode, unit.ValueVar.Value, newValue => unit.ValueVar.Value = newValue);
            // FindPort(null).Add(defaultValueControl);
        }
    }
}