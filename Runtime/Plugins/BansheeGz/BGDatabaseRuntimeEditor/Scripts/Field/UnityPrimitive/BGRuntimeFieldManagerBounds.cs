/*
<copyright file="BGRuntimeFieldManagerBounds.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldBoundsContract))]
    public class BGRuntimeFieldManagerBounds : BGRuntimeFieldManagerWithButton
    {
        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) => Popup(context, cellPointer);

        public static void Popup(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var val = (Bounds)cellPointer.Value;
            var cx = "" + val.center.x;
            var cy = "" + val.center.y;
            var cz = "" + val.center.z;
            var ex = "" + val.extents.x;
            var ey = "" + val.extents.y;
            var ez = "" + val.extents.z;
            BGRuntimeDatabaseEditor.Popup(400, 40, "Set value", () =>
            {
                var controlStyle = context.DefaultPopupControlStyle;
                var labelStyle = context.DefaultPopupLabelStyle;

                BGRuntimeUtility.Horizontal(() =>
                {
                    Label("x", labelStyle);
                    TextField(ref cx, controlStyle);
                    Label("y", labelStyle);
                    TextField(ref cy, controlStyle);
                    Label("z", labelStyle);
                    TextField(ref cz, controlStyle);
                });
                BGRuntimeUtility.Horizontal(() =>
                {
                    Label("width", labelStyle);
                    TextField(ref ex, controlStyle);
                    Label("height", labelStyle);
                    TextField(ref ey, controlStyle);
                    Label("depth", labelStyle);
                    TextField(ref ez, controlStyle);
                });

                return false;
            }, () =>
            {
                if (
                    float.TryParse(cx, out var newCX) &&
                    float.TryParse(cy, out var newCY) &&
                    float.TryParse(cz, out var newCZ) &&
                    float.TryParse(ex, out var newEX) &&
                    float.TryParse(ey, out var newEY) &&
                    float.TryParse(ez, out var newEZ)
                ) cellPointer.Value = new Bounds(new Vector3(newCX, newCY, newCZ), new Vector3(newEX, newEY, newEZ));
            });
        }
    }
}