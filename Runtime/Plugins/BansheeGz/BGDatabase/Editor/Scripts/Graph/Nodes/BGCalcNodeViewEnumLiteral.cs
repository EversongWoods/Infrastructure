/*
<copyright file="BGCalcNodeViewEnumLiteral.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGCalcNodeViewEnumLiteral : BGCalcNodeView
    {
        protected override string Title => Unit.Title;

        public BGCalcUnitEnumLiteral UnitLiteral => (BGCalcUnitEnumLiteral)Unit;

        public BGCalcNodeViewEnumLiteral(BGCalcGraphView graph, BGCalcUnitEnumLiteral unit) : base(graph, unit)
        {
            unit.OnEnumTypeChange += CheckPorts;
        }

        private void CheckPorts()
        {
            RemovePublicVar(BGCalcUnitEnumLiteral.ValueVarId);
            var valuePort = FindPort(portView => portView.Port is BGCalcValueOutputI);
            if (valuePort != null)
            {
                valuePort.DisconnectThePort();
                Graph.DeleteElements(new[] { valuePort });
            }

            var variable = UnitLiteral.GetVar(BGCalcUnitEnumLiteral.ValueVarId);
            var resultPort = UnitLiteral.ResultPort;
            if (variable != null && resultPort != null)
            {
                AddPublicVar(UnitLiteral.GetPublicVarLabel(BGCalcUnitEnumLiteral.ValueVarId), variable);
                AddOutputPort(resultPort);
            }
        }
    }
}