/*
<copyright file="BGCalcNodeViewRowBased.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcNodeViewRowBased : BGCalcNodeView
    {
        private readonly int sourcePortIndex;
        private BGCalcUnitDbRowBasedA RowBased => (BGCalcUnitDbRowBasedA)Unit;

        public BGCalcNodeViewRowBased(BGCalcGraphView graph, BGCalcUnitDbRowBasedA unit, int sourcePortIndex) : base(graph, unit)
        {
            this.sourcePortIndex = sourcePortIndex;
            unit.OnSourceChange += Rebuild;
        }

        private void Rebuild()
        {
            var portsToDisconnect = FindPorts(
                view => view.Port.Id == BGCalcUnitDbRowBasedA.IndexId
                        || view.Port.Id == BGCalcUnitDbRowBasedA.IdId
                        || view.Port.Id == BGCalcUnitDbRowBasedA.EntityId
                        || view.Port.Id == BGCalcUnitDbRowBasedA.NameId
            );
            foreach (var portView in portsToDisconnect) portView.DisconnectThePort();
            Graph.DeleteElements(portsToDisconnect);

            switch (RowBased.Source)
            {
                case BGCalcUnitSourceEnum.DB_Object:
                    AddInputPort(RowBased.EntityInput, sourcePortIndex);
                    break;
                case BGCalcUnitSourceEnum.Index:
                    AddInputPort(RowBased.IndexInput, sourcePortIndex);
                    break;
                case BGCalcUnitSourceEnum.Id:
                    AddInputPort(RowBased.IdInput, sourcePortIndex);
                    break;
                case BGCalcUnitSourceEnum.Name:
                    AddInputPort(RowBased.NameInput, sourcePortIndex);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("RowBased.Source");
            }


            MarkDirtyRepaint();
        }

        public override void Release()
        {
            RowBased.OnSourceChange -= Rebuild;
        }
    }
}