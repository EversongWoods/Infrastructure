/*
<copyright file="BGCalcNodeViewStart.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor.Experimental.GraphView;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcNodeViewStart : BGCalcNodeView
    {
        protected override string Title => "START";

        public BGCalcNodeViewStart(BGCalcGraphView graph, BGCalcUnitGraphStart unit) : base(graph, unit)
        {
            capabilities &= ~Capabilities.Deletable;
        }

        /*
        public override bool IsMovable()
        {
            return false;
        }
        */
    }
}