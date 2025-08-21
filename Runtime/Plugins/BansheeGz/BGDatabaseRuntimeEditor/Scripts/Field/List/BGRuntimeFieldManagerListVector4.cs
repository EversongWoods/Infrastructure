/*
<copyright file="BGRuntimeFieldManagerListVector4.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldListVector4Contract))]
    public class BGRuntimeFieldManagerListVector4 : BGRuntimeFieldManagerListA
    {
        private string newX;
        private string newY;
        private string newZ;
        private string newW;

        protected override void AddPanel(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var labelStyle = context.DefaultPopupLabelStyle;
            var controlStyle = context.DefaultPopupControlStyle;

            BGRuntimeUtility.Horizontal(() =>
            {
                Label("x", labelStyle);
                TextField(ref newX, controlStyle);
                Label("y", labelStyle);
                TextField(ref newY, controlStyle);
                Label("z", labelStyle);
                TextField(ref newZ, controlStyle);
                Label("w", labelStyle);
                TextField(ref newW, controlStyle);
                if (GUILayout.Button("Add", context.DefaultPopupButtonStyle))
                {
                    if (float.TryParse(newX, out var x) && float.TryParse(newY, out var y) && 
                        float.TryParse(newZ, out var z) && float.TryParse(newW, out var w))
                    {
                        var val = (List<Vector4>)cellPointer.Value;
                        if (val == null) val = new List<Vector4>();
                        val.Add(new Vector4(x, y, z, w));
                        cellPointer.Value = val;
                    }
                }
            });
        }
    }
}