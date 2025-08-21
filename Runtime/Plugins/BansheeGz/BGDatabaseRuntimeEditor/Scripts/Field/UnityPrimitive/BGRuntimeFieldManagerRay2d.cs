/*
<copyright file="BGRuntimeFieldManagerRay2d.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldRay2dContract))]
    public class BGRuntimeFieldManagerRay2d : BGRuntimeFieldManagerWithButton
    {
        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) => Popup(context, cellPointer);

        public static void Popup(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var val = (Ray2D)cellPointer.Value;
            var x = "" + val.origin.x;
            var y = "" + val.origin.y;
            var z = "" + val.direction.x;
            var w = "" + val.direction.y;
            BGRuntimeDatabaseEditor.Popup(300, 40, "Set value", () =>
            {
                var labelStyle = context.DefaultPopupLabelStyle;
                var controlStyle = context.DefaultPopupControlStyle;

                BGRuntimeUtility.Horizontal(() =>
                {
                    Label("x", labelStyle);
                    TextField(ref x, controlStyle);
                    Label("y", labelStyle);
                    TextField(ref y, controlStyle);
                });
                BGRuntimeUtility.Horizontal(() =>
                {
                    Label("dirX", labelStyle);
                    TextField(ref z, controlStyle);
                    Label("dirY", labelStyle);
                    TextField(ref w, controlStyle);
                });

                return false;
            }, () =>
            {
                if (float.TryParse(x, out var newX) &&
                    float.TryParse(y, out var newY) &&
                    float.TryParse(z, out var newZ) &&
                    float.TryParse(w, out var newW)) 
                    cellPointer.Value = new Ray2D(new Vector2( newX, newY), new Vector2(newZ, newW));
            });
        }
    }
}