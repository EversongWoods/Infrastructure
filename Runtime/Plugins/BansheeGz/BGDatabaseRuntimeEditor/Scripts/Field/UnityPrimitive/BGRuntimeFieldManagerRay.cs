/*
<copyright file="BGRuntimeFieldManagerRay.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldRayContract))]
    public class BGRuntimeFieldManagerRay : BGRuntimeFieldManagerWithButton
    {
        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) => Popup(context, cellPointer);

        public static void Popup(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var val = (Ray)cellPointer.Value;
            var cx = "" + val.origin.x;
            var cy = "" + val.origin.y;
            var cz = "" + val.origin.z;
            var ex = "" + val.direction.x;
            var ey = "" + val.direction.y;
            var ez = "" + val.direction.z;
            BGRuntimeDatabaseEditor.Popup(400, 40, "Set value", () =>
            {
                var labelStyle = context.DefaultPopupLabelStyle;
                var controlStyle = context.DefaultPopupControlStyle;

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
                    Label("dirX", labelStyle);
                    TextField(ref ex, controlStyle);
                    Label("dirY", labelStyle);
                    TextField(ref ey, controlStyle);
                    Label("dirZ", labelStyle);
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
                ) cellPointer.Value = new Ray(new Vector3(newCX, newCY, newCZ), new Vector3(newEX, newEY, newEZ));
            });
        }
    }
}