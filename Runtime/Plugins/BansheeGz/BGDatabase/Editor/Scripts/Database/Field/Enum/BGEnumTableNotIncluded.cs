/*
<copyright file="BGEnumTableNotIncluded.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEnumTableNotIncluded<T> : BGTableView<Enum> where T : struct, IComparable, IConvertible, IFormattable
    {
        private readonly List<Enum> allValues = new List<Enum>();
        private readonly List<Enum> values = new List<Enum>();
        private float colWidth = 220;

        private string filter = "";

        public BGEnumTableNotIncluded(BGFieldEnumListA<T> field, BGEntity entity) : base(null, null)
        {
            var array = Enum.GetValues(field.EnumType);
            if (array.Length != 0)
            {
                foreach (var constant in array) allValues.Add((Enum)constant);
                allValues.Sort();
            }

            Provider = () =>
            {
                values.Clear();
                values.AddRange(allValues);
                if (field.Mode != BGFieldEnumListModeEnum.ListWithDuplicates)
                {
                    var fieldValues = field[entity.Index];
                    if (fieldValues != null) values.RemoveAll(@enum => fieldValues.Contains(@enum));
                }

                if (!string.IsNullOrEmpty(filter)) values.RemoveAll(@enum => @enum.ToString().IndexOf(filter, StringComparison.OrdinalIgnoreCase) == -1);

                return values;
            };

            Add(new Column("Not included constants")
            {
                Gui = (e, context) =>
                {
                    GUILayout.Label(e.ToString(), BGStyle.CellLB, context.Options);
                    var lastRect = context.LastRect;
                    if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition))
                    {
                        var list = Provider();
                        if (CurrentRow < 0 || CurrentRow >= list.Count) return;
                        var value = field[entity.Index] ?? new List<Enum>();
                        value.Add(list[CurrentRow]);
                        field[entity.Index] = value;
                        BGEditorUtility.ExitGui();
                    }
                },
                GetWidth = () => colWidth,
                SetWidth = v => colWidth = v
            });
        }

        public override void Gui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.Label("Filter", BGStyle.Editor_label, GUILayout.Width(60));
                filter = GUILayout.TextField(filter, BGStyle.Editor_textField);
                var hasValue = !string.IsNullOrEmpty(filter);
                using (BGUsingEditor.DisableGUI(!hasValue))
                {
                    if (GUILayout.Button(new GUIContent("", "Clear filter value"),
                            hasValue ? BGStyle.ButtonClearFilterActive : BGStyle.ButtonClearFilter, GUILayout.Width(21))) filter = "";
                }
            });
            base.Gui();
        }
    }
}