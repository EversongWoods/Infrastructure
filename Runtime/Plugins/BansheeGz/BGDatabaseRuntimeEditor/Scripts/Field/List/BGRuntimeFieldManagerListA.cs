/*
<copyright file="BGRuntimeFieldManagerListA.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System.Collections;
using UnityEngine;

namespace Origine.BGDatabase
{
    public abstract class BGRuntimeFieldManagerListA : BGRuntimeFieldManagerWithButton
    {
        protected override string GetButtonText(BGFieldCellContext context)
        {
            var value = (IList)GetValue(context);
            if (value == null || value.Count == 0) return "[None]";

            var val = "";
            for (var i = 0; i < value.Count; i++)
            {
                if (i != 0) val += ", ";
                val += value[i];
            }

            return val;
        }

        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var scrollPane = new BGRuntimeScrollView(() =>
            {
                var labelStyle = context.DefaultPopupLabelStyle;
                var val = (IList)cellPointer.Value;
                if (val == null) GUILayout.Label("No values", labelStyle);
                else
                {
                    var style = context.GetPopupStyle(BGRuntimeStyle.CellLB);
                    var height = style.CalcSize(new GUIContent("Ty")).y; 
                    for (var i = 0; i < val.Count; i++)
                    {
                        var value = val[i];
                        BGRuntimeUtility.Horizontal(() =>
                        {
                            GUILayout.Label(value.ToString(), style, GUILayout.Height(height), GUILayout.ExpandWidth(true));
                            if (GUILayout.Button("", context.GetPopupStyle(BGRuntimeStyle.ButtonDelete), GUILayout.Height(height), GUILayout.Width( BGRuntimeUtility.MinHeight)))
                            {
                                val.RemoveAt(i);
                                cellPointer.Value = val;
                                GUIUtility.ExitGUI();
                            }
                        });
                    }
                }
            });
            BGRuntimeDatabaseEditor.Popup(500, 400, "Set value", () =>
            {
                AddPanel(context, cellPointer);
                scrollPane.Gui();
                return false;
            });
        }

        protected abstract void AddPanel(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer);
    }
}