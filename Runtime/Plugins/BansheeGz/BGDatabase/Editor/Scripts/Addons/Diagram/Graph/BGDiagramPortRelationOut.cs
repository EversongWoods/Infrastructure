/*
<copyright file="BGDiagramPortRelationOut.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEditor.Experimental.GraphView;

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramPortRelationOut : BGDiagramPortA
    {
        public BGDiagramPortRelationOut(BGAbstractRelationI relation)
            : base(false, false, ((BGField)relation).ValueType)
        {
            var field = ((BGField)relation);
            portName = $"{field.Name} [{BGAttribute.GetName(field.GetType())}]";
            name = GetPortName(field);
        }
        
        public static string GetPortName(BGField field) => field.Id.ToString();

    }
}