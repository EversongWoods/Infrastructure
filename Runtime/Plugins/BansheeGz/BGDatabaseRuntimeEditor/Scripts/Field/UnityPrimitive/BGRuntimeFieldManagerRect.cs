/*
<copyright file="BGRuntimeFieldManagerRect.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldRectContract))]
    public class BGRuntimeFieldManagerRect : BGRuntimeFieldManagerWithButton
    {
        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) => Popup(context, cellPointer);

        public static void Popup(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var val = (Rect)cellPointer.Value;
            var x = "" + val.x;
            var y = "" + val.y;
            var z = "" + val.width;
            var w = "" + val.height;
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
                    Label("width", labelStyle);
                    TextField(ref z, controlStyle);
                    Label("height", labelStyle);
                    TextField(ref w, controlStyle);
                });

                return false;
            }, () =>
            {
                if (float.TryParse(x, out var newX) &&
                    float.TryParse(y, out var newY) &&
                    float.TryParse(z, out var newZ) &&
                    float.TryParse(w, out var newW)) 
                    cellPointer.Value = new Rect(newX, newY, newZ, newW);
            });
        }
    }
}