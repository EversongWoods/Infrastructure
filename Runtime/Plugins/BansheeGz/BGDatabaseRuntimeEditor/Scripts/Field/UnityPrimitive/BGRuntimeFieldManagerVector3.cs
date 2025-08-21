/*
<copyright file="BGRuntimeFieldManagerVector3.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldVector3Contract))]
    public class BGRuntimeFieldManagerVector3 : BGRuntimeFieldManagerWithButton
    {
        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) => Popup(context, cellPointer);

        public static void Popup(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var val = (Vector3)cellPointer.Value;
            var x = "" + val.x;
            var y = "" + val.y;
            var z = "" + val.z;
            BGRuntimeDatabaseEditor.Popup(200, 40, "Set value", () =>
            {
                var labelStyle = context.DefaultPopupLabelStyle;
                var controlStyle = context.DefaultPopupControlStyle;

                BGRuntimeUtility.Horizontal(() =>
                {
                    Label("x", labelStyle);
                    TextField(ref x, controlStyle);
                    Label("y", labelStyle);
                    TextField(ref y, controlStyle);
                    Label("z", labelStyle);
                    TextField(ref z, controlStyle);
                });
                return false;
            }, () =>
            {
                if (float.TryParse(x, out var newX) && float.TryParse(y, out var newY) && float.TryParse(z, out var newZ)) 
                    cellPointer.Value = new Vector3(newX, newY, newZ);
            });
        }
    }
}