/*
<copyright file="BGDiagramPortA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor.Experimental.GraphView;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGDiagramPortA : Port, BGDiagramPortI
    {
        public string Caption => portName;

        protected BGDiagramPortA(bool input, bool allowMulti, Type type)
            : base(Orientation.Horizontal, input ? Direction.Input : Direction.Output, allowMulti ? Capacity.Multi : Capacity.Single, type)
        {
        }
    }
}