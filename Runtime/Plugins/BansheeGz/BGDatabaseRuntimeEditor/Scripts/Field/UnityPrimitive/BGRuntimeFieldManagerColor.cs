/*
<copyright file="BGRuntimeFieldManagerColor.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldColorContract))]
    public class BGRuntimeFieldManagerColor : BGRuntimeFieldManagerWithButton
    {
        protected override bool ButtonGui(BGFieldCellContext context)
        {
            var field = (BGFieldColorContract) context.field;
            var color = field[context.entity.Index];
            return DrawColor(context, color);
        }

        public static bool DrawColor(BGFieldCellContext context, Color color)
        {
            var button = GUILayout.Button("", context.last ? BGRuntimeStyle.CellButton : BGRuntimeStyle.CellButtonLB, context.options);
            var lastRect = GUILayoutUtility.GetLastRect();
            DrawTexture(color, new Rect(lastRect.x + 2, lastRect.y + 2, lastRect.width - 4, lastRect.height - 4));
            return button;
        }

        private static void DrawTexture(Color color, Rect rect)
        {
            if (!BGRuntimeUtility.EventIsRepaint) return;
            var oldColor = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = oldColor;
        }

        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) => Popup(context, cellPointer);

        public static void Popup(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var val = (Color)cellPointer.Value;
            var x = val.r;
            var y = val.g;
            var z = val.b;
            var w = val.a;
            BGRuntimeDatabaseEditor.Popup(300, 200, "Set value", () =>
            {
                var controlStyle = context.DefaultPopupControlStyle;
                var labelStyle = context.DefaultPopupLabelStyle;;

                BGRuntimeUtility.Horizontal(() =>
                {
                    Label("Color", labelStyle);
                    var lastRect = GUILayoutUtility.GetRect(BGRuntimeUtility.MinHeight, BGRuntimeUtility.MinHeight, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                    DrawTexture(new Color(x,y,z,w), new Rect(lastRect.x + 2, lastRect.y + 2, lastRect.width - 4, lastRect.height - 4) );
                });
                BGRuntimeUtility.Horizontal(() =>
                {
                    Label("r", labelStyle);
                    x = GUILayout.HorizontalSlider(x, 0, 1);
                });
                BGRuntimeUtility.Horizontal(() =>
                {
                    Label("g", labelStyle);
                    y = GUILayout.HorizontalSlider(y, 0, 1);
                });
                BGRuntimeUtility.Horizontal(() =>
                {
                    Label("b", labelStyle);
                    z = GUILayout.HorizontalSlider(z, 0, 1);
                });
                BGRuntimeUtility.Horizontal(() =>
                {
                    Label("a", labelStyle);
                    w = GUILayout.HorizontalSlider(w, 0, 1);
                });
                var exit = false;
                BGRuntimeUtility.Horizontal(() =>
                {
                    if (GUILayout.Button("Cancel")) exit = true;
                    if (GUILayout.Button("Ok"))
                    {
                        cellPointer.Value = new Color(x,y,z,w);
                        exit = true;
                    }
                });
                return exit;
            });
        }
    }
}