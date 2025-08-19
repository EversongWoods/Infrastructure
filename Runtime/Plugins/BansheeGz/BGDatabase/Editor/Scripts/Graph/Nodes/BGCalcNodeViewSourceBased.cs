/*
<copyright file="BGCalcNodeViewSourceBased.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcNodeViewSourceBased : BGCalcNodeView
    {
        private BGCalcUnitWithSource SourceBased => (BGCalcUnitWithSource)Unit;

        public BGCalcNodeViewSourceBased(BGCalcGraphView graph, BGCalcUnitWithSource unit) : base(graph, unit)
        {
            unit.OnSourceChange += Rebuild;
        }

        private void Rebuild()
        {
            var portsToDisconnect = FindPorts(view => view.Port.Id == BGCalcUnitWithSource.InIndex || view.Port.Id == BGCalcUnitWithSource.InId
                                                                                                   || view.Port.Id == BGCalcUnitWithSource.InObject || view.Port.Id == BGCalcUnitWithSource.InName);
            foreach (var portView in portsToDisconnect) portView.DisconnectThePort();
            Graph.DeleteElements(portsToDisconnect);

            switch (SourceBased.Source)
            {
                case BGCalcUnitSourceEnum.DB_Object:
                    AddPorts(true, new List<BGCalcValueInputI> { SourceBased.DbObjectInput });
                    break;
                case BGCalcUnitSourceEnum.Index:
                    AddPorts(true, new List<BGCalcValueInputI> { SourceBased.IndexInput });
                    break;
                case BGCalcUnitSourceEnum.Id:
                    AddPorts(true, new List<BGCalcValueInputI> { SourceBased.IdInput });
                    break;
                case BGCalcUnitSourceEnum.Name:
                    AddPorts(true, new List<BGCalcValueInputI> { SourceBased.NameInput });
                    break;
                default:
                    throw new ArgumentOutOfRangeException("SourceBased.Source");
            }


            MarkDirtyRepaint();
        }

        public override void Release()
        {
            SourceBased.OnSourceChange -= Rebuild;
        }
    }
}