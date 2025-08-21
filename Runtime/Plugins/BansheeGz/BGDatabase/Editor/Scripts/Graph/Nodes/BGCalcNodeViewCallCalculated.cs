/*
<copyright file="BGCalcNodeViewCallCalculated.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGCalcNodeViewCallCalculated : BGCalcNodeView
    {
        protected override string Title => Unit.Title;

        public BGCalcUnitCallCalculated UnitCall => (BGCalcUnitCallCalculated)Unit;

        public BGCalcNodeViewCallCalculated(BGCalcGraphView graph, BGCalcUnitCallCalculated unit) : base(graph, unit)
        {
            unit.OnCellChange += CheckPorts;
        }

        private void CheckPorts()
        {
            var ports = FindPorts(portView => portView.Port is BGCalcValueInputI || portView.Port is BGCalcValueOutputI);
            if (ports.Count > 0)
            {
                foreach (var port in ports) port.DisconnectThePort();
                Graph.DeleteElements(ports);
            }

            AddPorts(true, Unit.InValues);
            AddPorts(false, Unit.OutValues);
        }
    }
}