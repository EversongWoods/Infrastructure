/*
<copyright file="BGRuntimeFieldManagerEnumList.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldEnumListContract))]
    public class BGRuntimeFieldManagerEnumList : BGRuntimeFieldManagerWithButton
    {
        protected override string GetButtonText(BGFieldCellContext context)
        {
            var value = (List<Enum>)GetValue(context);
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
            var values = Enum.GetValues(((BGFieldEnumListContract)cellPointer.Field).EnumType);
            var scrollPane = new BGRuntimeScrollView(() =>
            {
                var val = (List<Enum>)cellPointer.Value;
                foreach (var value in values)
                {
                    BGRuntimeUtility.Horizontal(() =>
                    {
                        var style = context.GetPopupStyle(BGRuntimeStyle.CellLB);
                        var text = value.ToString();
                        var size = style.CalcSize(new GUIContent(text));
                        
                        GUILayout.Label(text, style, GUILayout.Height(size.y), GUILayout.ExpandWidth(true));
                        var contains = val != null && val.Contains(value);
                        var newValue = GUILayout.Toggle(contains, "", context.GetPopupStyle(BGRuntimeStyle.CellToggle), GUILayout.Width(30), GUILayout.Height(size.y));
                        if (contains != newValue)
                        {
                            if (newValue)
                            {
                                if (val == null) val = new List<Enum>();
                                val.Add((Enum) value);
                            }
                            else
                            {
                                val.RemoveAll(v => Equals(v, value));
                            }
                            cellPointer.Value = val;
                        }
                    });
                }
            });
            BGRuntimeDatabaseEditor.Popup(200, 400, "Set value", () =>
            {
                scrollPane.Gui();
                return false;
            });
        }
    }
}