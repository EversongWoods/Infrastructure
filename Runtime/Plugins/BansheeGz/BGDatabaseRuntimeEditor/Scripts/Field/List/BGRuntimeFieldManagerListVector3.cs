/*
<copyright file="BGRuntimeFieldManagerListVector3.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldListVector3Contract))]
    public class BGRuntimeFieldManagerListVector3 : BGRuntimeFieldManagerListA
    {
        private string newX;
        private string newY;
        private string newZ;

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
                if (GUILayout.Button("Add", context.DefaultPopupButtonStyle))
                {
                    if (float.TryParse(newX, out var x) && float.TryParse(newY, out var y) && float.TryParse(newZ, out var z))
                    {
                        var val = (List<Vector3>)cellPointer.Value;
                        if (val == null) val = new List<Vector3>();
                        val.Add(new Vector3(x, y, z));
                        cellPointer.Value = val;
                    }
                }
            });
        }
    }
}