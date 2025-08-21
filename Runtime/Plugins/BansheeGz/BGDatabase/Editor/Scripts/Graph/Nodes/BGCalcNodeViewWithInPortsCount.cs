/*
<copyright file="BGCalcNodeViewWithInPortsCount.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Globalization;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcNodeViewWithInPortsCount : BGCalcNodeView
    {
        protected override string Title => Unit.Title;
        
        private BGCalcUnitWithInPortsCount UnitWithInPortCount => (BGCalcUnitWithInPortsCount)Unit;

        protected override bool IsDelayed(BGCalcVarLite variable) => variable.Id == BGCalcUnitWithInPortsCount.CountVarId;
        public BGCalcNodeViewWithInPortsCount(BGCalcGraphView graph, BGCalcUnitWithInPortsCount unit) : base(graph, unit) => unit.OnCountChange += CheckPorts;

        public override void Release() => UnitWithInPortCount.OnCountChange -= CheckPorts;

        private void CheckPorts()
        {
            var count = UnitWithInPortCount.Count;
            var inPorts = FindPorts(port => port.Port.PortType == BGCalcPortTypeEnum.ValueIn 
                                            && int.TryParse(port.Port.Id, NumberStyles.Integer, CultureInfo.InvariantCulture, out _));
            var existingCount = inPorts.Count;
            if (count != existingCount)
            {
                if (count > existingCount)
                    for (var i = existingCount; i < count; i++)
                        inputContainer.Add(new BGCalcPortView(this, UnitWithInPortCount.GetInput(i)));
                else
                    // var edgesToRemove = new List<Edge>(); 
                    for (var i = existingCount - 1; i >= count; i--)
                    {
                        var portView = inPorts[i];
                        // if(portView.connected)edgesToRemove.AddRange(portView.connections);
                        portView.DisconnectThePort();
                        inputContainer.Remove(portView);
                    }
                // if(edgesToRemove.Count > 0) Graph.DeleteElements(edgesToRemove);
            }

            MarkDirtyRepaint();
        }

    }
}