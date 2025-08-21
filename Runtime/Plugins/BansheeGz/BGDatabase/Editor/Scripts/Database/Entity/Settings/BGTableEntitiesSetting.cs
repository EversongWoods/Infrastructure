/*
<copyright file="BGTableEntitiesSetting.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableEntitiesSetting
    {
        public const int PopupHeight = 500;
        private readonly BGMetaEntity meta;
        private readonly BGHiddenFieldsFilter hiddenFields;
        private readonly BGEntityColumnOrder columnOrder;
        private readonly BGPinnedColumnFilter pinnedColumns;
        private readonly Action onChange;
        private GUIContent buttonContent;

        public BGEntityColumnOrder ColumnOrder => columnOrder;

        private List<string> UniquePresetName
        {
            get
            {
                var list = BGSettingsEditor.Model.GetColumnPresetNames(meta.Id);
                if (BGUtil.IsEmpty(list)) return list;
                var usedNames = new HashSet<string>(new string[]{"default"});
                for (var i = 0; i < list.Count; i++)
                {
                    var name = list[i];
                    var baseName = name;
                    var j = 0;
                    while (usedNames.Contains(name))
                    {
                        name = baseName + j++;
                        if (j > 10000) throw new Exception("Is it real?");
                    }
                    usedNames.Add(name);
                    if (j > 0) list[i] = name;
                }
                return list;
            }
        }

        public BGTableEntitiesSetting(BGMetaEntity meta, Action onChange)
        {
            this.meta = meta;
            this.onChange = onChange;

            hiddenFields = new BGHiddenFieldsFilter(meta);
            hiddenFields.OnChange += onChange;

            columnOrder = new BGEntityColumnOrder(meta);
            columnOrder.OnChange += onChange;

            pinnedColumns = new BGPinnedColumnFilter(meta);
            pinnedColumns.OnChange += onChange;
        }

        public void Gui()
        {
            var list = BGSettingsEditor.Model.GetHiddenFieldsList(meta.Id);
            var count = list?.Count ?? 0;
//            if (!GUILayout.Button("" + count, count == 0 ? BGStyle.Button : new GUIStyle(BGStyle.Button) {normal = {textColor = Color.red}})) return;

            BGEditorUtility.Assign(ref buttonContent, () => new GUIContent("", "Table settings (hidden fields, columns order, pinned columns).\r\n [0] hidden fields "));
            if (!GUILayout.Button(count == 0 ? buttonContent : new GUIContent("", "Table settings (hidden fields, columns order, pinned columns).\r\n [" + count + "] hidden field(s) "),
                    count == 0 ? BGStyle.Settings : BGStyle.SettingsRed)) return;
            
            var mousePos = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);

            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Open columns settings"), false, () =>
            {
                var tabbed = new TabbedView(hiddenFields, columnOrder, pinnedColumns);
                BGPopup.Popup("Table settings", 460, PopupHeight, popup =>
                {
                    ShowPreset();
                    tabbed.Gui();
                }, null, () => mousePos);
            });
            menu.AddSeparator("");
            menu.AddDisabledItem(new GUIContent("\u2193    Presets    \u2193"));
            var active = BGSettingsEditor.Model.GetActiveColumnPreset(meta.Id);
            if (active == -1) menu.AddDisabledItem(new GUIContent("default"), true);
            else
                menu.AddItem(new GUIContent("default"), false, () =>
                {
                    BGSettingsEditor.Model.SetActiveColumnPreset(meta.Id, -1);
                    onChange?.Invoke();
                    BGSettingsEditor.FireChange();
                });

            var presetNames = UniquePresetName;
            if (!BGUtil.IsEmpty(presetNames))
            {
                for (var i = 0; i < presetNames.Count; i++)
                {
                    var name = presetNames[i];
                    if (i == active) menu.AddDisabledItem(new GUIContent(name), true);
                    else
                    {
                        var index = i;
                        menu.AddItem(new GUIContent(name), false, () =>
                        {
                            BGSettingsEditor.Model.SetActiveColumnPreset(meta.Id, index);
                            onChange?.Invoke();
                            BGSettingsEditor.FireChange();
                        });
                    }
                }
            }

            menu.ShowAsContext();
        }

        private void ShowPreset()
        {
            BGEditorUtility.Horizontal(() =>
            {
                if (BGEditorUtility.Button(new GUIContent("New", "Create a new preset"), 40))
                {
                    var index = BGSettingsEditor.Model.AddColumnPreset(meta.Id);
                    BGSettingsEditor.Model.RenameColumnPreset(meta.Id, index, "NewPreset" + index);
                    BGSettingsEditor.Model.SetActiveColumnPreset(meta.Id, index);
                    BGSettingsEditor.FireChange();
                    onChange?.Invoke();
                }

                using (BGUsingEditor.LabelWidth(50))
                {
                    var presetNames = UniquePresetName;
                    var count = presetNames == null ? 1 : 1 + presetNames.Count;
                    var names = new string[count];
                    names[0] = "default";
                    for (var i = 1; i < count; i++) names[i] = presetNames[i - 1];
                    var currentIndex = BGSettingsEditor.Model.GetActiveColumnPreset(meta.Id) + 1;
                    BGEditorUtility.Popup("Preset", currentIndex, names, newValue =>
                    {
                        BGSettingsEditor.Model.SetActiveColumnPreset(meta.Id, newValue - 1);
                        BGSettingsEditor.FireChange();
                        onChange?.Invoke();
                    });

                    using (BGUsingEditor.DisableGUI(currentIndex == 0))
                    {
                        BGEditorUtility.TextField("Name", currentIndex == 0 ? "default" : BGSettingsEditor.Model.GetColumnPresetNames(meta.Id)[currentIndex - 1], newValue =>
                        {
                            BGSettingsEditor.Model.RenameColumnPreset(meta.Id, currentIndex - 1, newValue);
                            BGSettingsEditor.FireChange();
                        });

                        if (BGEditorUtility.Button(new GUIContent("Delete", "Delete current preset"), 50))
                        {
                            BGSettingsEditor.Model.RemoveColumnPreset(meta.Id, currentIndex - 1);
                            if (BGSettingsEditor.Model.GetColumnPresetNames(meta.Id).Count <= currentIndex - 1) BGSettingsEditor.Model.SetActiveColumnPreset(meta.Id, currentIndex - 2);
                            BGSettingsEditor.FireChange();
                            onChange?.Invoke();
                        }
                    }
                }
            });
        }

        private class TabbedView : BGTabbedViewCompact
        {
            private readonly BGHiddenFieldsFilter hiddenFields;
            private readonly BGEntityColumnOrder columnOrder;
            private readonly BGPinnedColumnFilter pinnedColumns;

            public TabbedView(BGHiddenFieldsFilter hiddenFields, BGEntityColumnOrder columnOrder, BGPinnedColumnFilter pinnedColumns)
                : base(new[] { "Hidden fields", "Columns order", "Pinned columns" }, new BGView[]
                {
                    new DefaultView(hiddenFields.Gui),
                    new DefaultView(columnOrder.Gui),
                    new DefaultView(pinnedColumns.Gui),
                })
            {
                this.hiddenFields = hiddenFields;
                this.columnOrder = columnOrder;
                this.pinnedColumns = pinnedColumns;
                ExpandHeight = true;
            }

            public override void Gui()
            {
                Options[0].text = "Hidden fields" + (hiddenFields.On ? "[on]" : "[off]");
                Options[1].text = "Columns order" + (columnOrder.On ? "[on]" : "[off]");
                Options[2].text = "Pinned columns" + (pinnedColumns.On ? "[on]" : "[off]");
                base.Gui();
            }
        }
    }
}