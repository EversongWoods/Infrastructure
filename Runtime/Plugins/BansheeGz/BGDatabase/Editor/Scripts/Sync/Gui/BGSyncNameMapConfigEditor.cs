/*
<copyright file="BGSyncNameMapConfigEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSyncNameMapConfigEditor
    {
        public event Action OnChange;

        private MetaTreeNameMapConfig metaTree;
        private readonly bool forEditor;

        public BGSyncNameMapConfigEditor(bool forEditor = false)
        {
            this.forEditor = forEditor;
        }

        public void Gui(BGSyncNameMapConfig mapConfig, bool enabled, Action<bool> setter)
        {
            BGEditorUtility.Toggle("Enable", enabled, setter);
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Status: ");
                if (!enabled || mapConfig == null) BGEditorUtility.Label("Disabled");
                else
                {
                    var error = mapConfig.GetError(BGRepo.I);
                    if (error != null) GUILayout.Label("Error: " + error, BGStyle.Attention);
                    else BGEditorUtility.Label("Ok! " + " (metas=" + mapConfig.CountMetas + ", fields=" + mapConfig.CountFields + ")");
                }
                BGEditorUtility.Label(new GUIContent(" [hover mouse over to view DESCRIPTION]", "Names mapping config allows to map database tables/fields names to Excel/GoogleSheet sheets names/headers values"));

                GUILayout.FlexibleSpace();
            });
            if (enabled)
            {
                if (metaTree == null)
                {
                    metaTree = new MetaTreeNameMapConfig(mapConfig, this);
                    if (forEditor)
                    {
                        metaTree.UseScrollView = true;
                        metaTree.HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 6;
                    }
                }
                else metaTree.mapConfig = mapConfig;
                metaTree.Gui();
            }
        }

        private class MetaTreeNameMapConfig : BGTreeViewMeta
        {
            public BGSyncNameMapConfig mapConfig;
            private readonly BGSyncNameMapConfigEditor editor;

            public MetaTreeNameMapConfig(BGSyncNameMapConfig mapConfig, BGSyncNameMapConfigEditor editor) : base(new TreeConfig()
            {
                IncludeFields = true
            })
            {
                this.mapConfig = mapConfig;
                this.editor = editor;
                UseScrollView = false;

                CustomHeader = () =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        //------------------- header
                        GUILayout.Label("Names mappings", BGStyle.CellHeader);

                        var lastRect = GUILayoutUtility.GetLastRect();
                        if (GUI.Button(new Rect(lastRect) { x = lastRect.x + 5, width = 80, height = 16, y = lastRect.y + 2 }, "Expand All", BGStyle.Button))
                        {
                            foreach (var root in Roots) root.Collapsed = false;
                            GUIUtility.ExitGUI();
                        }

                        if (GUI.Button(new Rect(lastRect) { x = lastRect.x + 90, width = 82, height = 16, y = lastRect.y + 2 }, "Collapse All", BGStyle.Button))
                        {
                            foreach (var root in Roots) root.Collapsed = true;
                            GUIUtility.ExitGUI();
                        }

                        using (BGUsingEditor.DisableGUI(mapConfig == null || mapConfig.CountMetas == 0))
                        {
                            if (GUI.Button(new Rect(lastRect) { x = lastRect.x + 175, width = 80, height = 16, y = lastRect.y + 2 }, "Clear", BGStyle.Button))
                                BGEditorUtility.Confirm("Are you sure you want to clear all mappings?", () =>
                                {
                                    mapConfig.Clear();
                                    FireEditorEvent();
                                });
                        }
                    });
                };
            }

            private void FireEditorEvent()
            {
                editor.OnChange?.Invoke();

                if (!editor.forEditor) return;
                BGSettingsEditor.FireChange();
            }

            protected override void ItemUi(BGMetaObject obj, GUIStyle guiStyle, bool isCurrent)
            {
                var styleNo = BGStyle.CellLB;
                var styleIncluded = BGStyle.CellIncluded;

                if (obj is BGMetaEntity meta)
                {
                    //================================== meta
                    var metaSettings = mapConfig.GetMetaMap(meta.Id.ToString());
                    var style = metaSettings != null && metaSettings.HasMapping ? styleIncluded : styleNo;

                    GUILayout.Label("Meta [" + meta.DisplayName + "] " + meta.Name, style, GUILayout.ExpandWidth(true), BGEditorUtility.MinRowHeightOption);

                    Name(metaSettings, 220, () => mapConfig.EnsureMetaMap(meta.Id.ToString()));
                }
                else
                {
                    //===================================  field
                    var field = (BGField)obj;
                    var metaSettings = mapConfig.GetMetaMap(field.MetaId.ToString());
                    var fieldSetting = metaSettings?.GetFieldMap(field.Id.ToString());
                    var style = fieldSetting != null && fieldSetting.HasMapping ? styleIncluded : styleNo;

                    GUILayout.Label("Field: [" + field.DisplayName + "] " + obj.Name, style, GUILayout.ExpandWidth(true), BGEditorUtility.MinRowHeightOption);

                    Name(fieldSetting, 200, () =>
                    {
                        if (metaSettings == null) metaSettings = mapConfig.EnsureMetaMap(field.MetaId.ToString());
                        return metaSettings.EnsureFieldMap(field.Id.ToString());
                    });
                }
            }

            private void Name(BGSyncNameMapConfig.NameMap metaSettings, int width, Func<BGSyncNameMapConfig.NameMap> newAction)
            {
                var name = metaSettings != null ? metaSettings.Name ?? "" : "";
                var newName = GUILayout.TextField(name ?? "", string.IsNullOrEmpty(name) ? BGStyle.CellNoValue : BGStyle.Cell, GUILayout.Width(width), BGEditorUtility.MinRowHeightOption);
                if (string.Equals(name, newName)) return;

                if (string.IsNullOrEmpty(newName))
                {
                    if (metaSettings != null)
                    {
                        metaSettings.Name = null;
                        FireEditorEvent();
                    }
                }
                else
                {
                    if (metaSettings == null) metaSettings = newAction();
                    metaSettings.Name = newName;
                    FireEditorEvent();
                }
            }
        }
    }
}