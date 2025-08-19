/*
<copyright file="BGBatchUpdateWindow.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// Change field values for multiple selected rows
    /// </summary>
    public class BGBatchUpdateWindow : EditorWindow
    {
        private BGEditorUtility.EditorFloatingEffect effect;
        private BGMetaEntity meta;
        private readonly FieldChoser fieldChoser = new FieldChoser();
        private BGFieldManagerA fieldManager;
        private BGField fieldDelegate;

        public static void OpenBatchUpdateWindow()
        {
            var instance = CreateInstance<BGBatchUpdateWindow>();
            instance.titleContent = new GUIContent("Batch update");
            instance.Show();
        }

        private void OnGUI()
        {
            BGEditorUtility.WindowLayout("Batch update", Gui);
        }

        private void Gui()
        {
            BGEditorUtility.HelpBox("This utility set field values for multiple (selected/all) rows at once", MessageType.Info);

            string error = null;
            var table = BGEntitySelection.RetrieveFromActiveTable(ref error, SelectionChanged);
            if (error == null) Gui(table);
            else ShowError(error);
            /*
            if (!BGRepoWindow.Active)
            {
                ShowError("BGDatabase window is not active");
            }
            else
            {
                var window = BGRepoWindow.Instance;
                if (window == null || window.TabbedView == null)
                {
                    ShowError("Can not obtain reference to BGDatabase window");
                }
                else
                {
                    var view = window.TabbedView.Views[window.TabbedView.SelectedTab];
                    if (!(view is BGSplitPaneDatabase))
                    {
                        ShowError("Database tab is currently inactive in BGDatabase window");
                    }
                    else
                    {
                        var viewType = view as BGSplitPaneDatabase;
                        if (viewType.RightView == null || viewType.RightView.Delegate == null || !(viewType.RightView.Delegate is BGEntitySelection.EntitySelectionProvider))
                        {
                            ShowError("It looks like meta not selected or the currently selected meta does not support multiple selections");
                        }
                        else
                        {
                            if (viewType.LeftView != null && viewType.LeftView.Delegate != null && viewType.LeftView.Delegate is BGListViewMeta)
                            {
                                var listView = viewType.LeftView.Delegate as BGListViewMeta;
                                listView.SelectionChanged -= SelectionChanged;
                                listView.SelectionChanged += SelectionChanged;
                            }

                            var table = viewType.RightView.Delegate as BGEntitySelection.EntitySelectionProvider;
                            if (table.EntitySelection == null)
                            {
                                ShowError("Unknown error: EntitySelection is null");
                            }
                            else
                            {
                                Gui(table.EntitySelection);
                            }
                        }
                    }
                }
            }
            */

            if (effect != null)
                if (!effect.Process())
                    effect = null;
        }

        private void Gui(BGTableEntities table)
        {
            var tableEntitySelection = table?.EntitySelection;
            if (tableEntitySelection == null) return;
            tableEntitySelection.SelectionChanged -= SelectionChanged;
            tableEntitySelection.SelectionChanged += SelectionChanged;

            if (fieldChoser.stateChanged == null) fieldChoser.stateChanged = FieldChanged;

            BGMetaEntity currentMeta;
            if (tableEntitySelection.Meta == null || tableEntitySelection.Meta.IsDeleted) currentMeta = null;
            else currentMeta = tableEntitySelection.Meta;
            if (!Equals(meta, currentMeta))
            {
                meta = currentMeta;
                fieldChoser.Meta = meta;
            }

            fieldChoser.CheckValid();

            if (meta == null) ShowError("Meta not selected in BGDatabase window");
            else
            {
                var labelWidth = 140;
                var windowWidth = position.width;

                using (BGUsingEditor.LabelWidth(labelWidth))
                {
                    using (BGUsingEditor.DisableGUI(true))
                    {
                        EditorGUILayout.TextField("Meta", meta.Name, BGStyle.Editor_textField);
                    }

//                    EditorGUILayout.TextField("Selected rows count", "" + tableEntitySelection.Count, BGStyle.Editor_textField);
//                    EditorGUILayout.TextField("Current field",, BGStyle.Editor_textField);
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Selected rows count", labelWidth);
                        GUILayout.Label("" + tableEntitySelection.Count, tableEntitySelection.Count == 0 ? BGStyle.RedText : BGStyle.Editor_label);
                    });
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Current field", labelWidth);
                        GUILayout.Label(fieldChoser.Current == null ? "None" : fieldChoser.Current.Name, fieldChoser.Current == null ? BGStyle.RedText : BGStyle.CellHeader);
                    });


                    var valid = false;
                    if (fieldChoser.Current == null) OneLineError("Choose the field below");
                    /*
                    else if (tableEntitySelection.Count == 0)
                    {
                        OneLineError("Select at least 1 row in BGDatabase window using 'S' column");
                    }
                    */
                    else if (fieldManager == null) OneLineError("ERROR: fieldManager is null");
                    else
                    {
                        valid = true;
                        BGEditorUtility.Horizontal(() =>
                        {
//                            BGEditorUtility.Label(fieldChoser.Current.Name, labelWidth);
                            BGEditorUtility.Label("", labelWidth);
                            var fieldEditorWidth = Mathf.Max(100, windowWidth - labelWidth - 20);

                            fieldManager.Edit(new BGEntityViewContext(BGEntityViewContext.ModeEnum.Editor, null),
                                fieldDelegate, fieldDelegate.Meta.GetEntity(0), new BGFieldViewContext(fieldEditorWidth, BGEditorUtility.MinRowHeight, 0, 1));
                        });
                    }

                    fieldChoser.Gui(windowWidth - 20);
                    GUILayout.FlexibleSpace();

                    BGEditorUtility.Horizontal(() =>
                    {
                        using (BGUsingEditor.DisableGUI(!valid || meta.CountEntities == 0))
                        {
                            if (BGEditorUtility.Button("Update all " + tableEntitySelection.Meta.CountEntities + " rows!"))
                                BGEditorUtility.Confirm("Are you sure you want to update all " + tableEntitySelection.Meta.CountEntities + " rows?", () =>
                                {
                                    UpdateRows(meta.EntitiesToList());
                                });
                        }

                        var visible = table.Provider();
                        using (BGUsingEditor.DisableGUI(!valid || visible.Count == 0))
                        {
                            if (BGEditorUtility.Button("Update visible " + visible.Count + " rows!"))
                                BGEditorUtility.Confirm("Are you sure you want to update visible " + visible.Count + " rows?", () =>
                                {
                                    UpdateRows(visible);
                                });
                        }

                        using (BGUsingEditor.DisableGUI(!valid || tableEntitySelection.Count == 0))
                        {
                            if (BGEditorUtility.Button("Update selected " + tableEntitySelection.Count + " rows!")) UpdateRows(tableEntitySelection.EntitiesToList());
                        }
                    });
                }
            }
        }

        private void UpdateRows(List<BGEntity> entities)
        {
            if (entities == null || entities.Count == 0) return;
            effect = new BGEditorUtility.EditorFloatingEffect(this, "Rows updated!");
            effect.Start(Event.current.mousePosition - new Vector2(0, 21));


            var repoProtection = BGAddonManagerModding.RepoProtection;
            entities.ForEach(entity =>
            {
                if (repoProtection != null && repoProtection.IsEditDisabled(entity.MetaId, fieldChoser.Current.Id, entity.Id)) return;

                fieldChoser.Current.CopyValue(fieldDelegate, fieldDelegate.Meta.GetEntity(0).Id, 0, entity.Id);
            });
            fieldChoser.Current.Meta.Repo.Events.FireAnyChange();
        }

        private void SelectionChanged()
        {
            Repaint();
        }

        private void OneLineError(string message)
        {
            GUILayout.Label(message, BGStyle.Attention);
        }

        private void FieldChanged()
        {
            if (fieldChoser.Current == null) fieldManager = null;
            else
            {
                var repo = new BGRepo();
                var metaDelegate = new BGMetaRow(repo, fieldChoser.Current.Meta.Name);
                metaDelegate.NewEntity();
                fieldDelegate = fieldChoser.Current is BGFieldEntityName ? metaDelegate.NameField : fieldChoser.Current.CloneTo(metaDelegate, false);
                switch (fieldChoser.Current)
                {
                    case BGRelationI relation:
                        relation.RelatedMeta.CloneTo(repo, null, field => field is BGFieldEntityName, true);
                        break;
                    case BGManyTablesRelationI manyRelation:
                    {
                        var relatedMetas = manyRelation.RelatedMetas;
                        foreach (var relatedMeta in relatedMetas) relatedMeta.CloneTo(repo, null, field => field is BGFieldEntityName, true);

                        break;
                    }
                }

                fieldManager = BGFieldManagerA.GetManager(fieldDelegate.GetType(), true);
            }
        }

        private void ShowError(string message)
        {
            BGEditorUtility.HelpBox(message, MessageType.Error);
        }

        private class FieldChoser
        {
            private readonly List<BGField> fields = new List<BGField>();

            private BGMetaEntity meta;
            private BGField current;
            private GUIStyle midButtonToggled;
            public Action stateChanged;
            private GUIStyle rightButtonToggled;

            public BGField Current
            {
                get
                {
                    if (current != null && current.IsDeleted) current = null;
                    return current;
                }
            }

            public BGMetaEntity Meta
            {
                set
                {
                    meta = value;
                    current = null;
                }
            }


            public void Gui(float totalWidth)
            {
                if (meta == null || meta.IsDeleted)
                {
                    BGEditorUtility.HelpBox("Window content is outdated", MessageType.Warning);
                    return;
                }

                fields.Clear();
                meta.FindFields(fields, field => !(field is BGFieldNested) && !BGLocalizationEditorUglyHacks.ExcludedFromBatchUpdate(field));
                for (var i = 0; i < fields.Count; i++)
                {
                    var currentWidth = 0f;
                    BGEditorUtility.Horizontal(() =>
                    {
                        var index = 0;
                        while (currentWidth < totalWidth && i < fields.Count)
                        {
                            var field = fields[i];

                            var style = Equals(current, field) ? MidButtonToggled : BGStyle.Editor_miniButtonMid;
                            var content = new GUIContent(field.Name, field.Comment);
                            var padding = 4;
                            var width = style.CalcSize(content).x + padding;
                            currentWidth += width;

                            var lastInARow = false;
                            if (i == fields.Count - 1) lastInARow = true;
                            else
                            {
                                var nextField = fields[i + 1];
                                var nextFieldContent = new GUIContent(nextField.Name, nextField.Comment);
                                var nextFieldWidth = style.CalcSize(nextFieldContent).x + padding;
                                if (currentWidth + nextFieldWidth >= totalWidth) lastInARow = true;
                            }

                            if (lastInARow) style = Equals(current, field) ? RightButtonToggled : BGStyle.Editor_miniButtonRight;

                            if (GUILayout.Button(content, style, GUILayout.Width(width)))
                            {
                                current = field;
                                BGEditorUtility.ResetHotControl();
                                stateChanged?.Invoke();
                            }

                            if (lastInARow) break;

                            i++;
                            index++;
                        }
                    });
                }
            }

            public void CheckValid()
            {
                if (meta == null) return;
                if (meta.IsDeleted) Meta = null;
                /*
                else
                {
                    foreach (var field in fields)
                    {
                        if (!field.IsDeleted) continue;

                        Init(meta);
                        return;
                    }
                }
            */
            }

            private GUIStyle MidButtonToggled => GetToggledStyle(ref midButtonToggled, BGStyle.Editor_miniButtonMid);

            private GUIStyle RightButtonToggled => GetToggledStyle(ref rightButtonToggled, BGStyle.Editor_miniButtonRight);

            private static GUIStyle GetToggledStyle(ref GUIStyle guiStyle, GUIStyle editorMiniButtonLeft)
            {
                if (guiStyle != null) return guiStyle;
                guiStyle = new GUIStyle(editorMiniButtonLeft)
                {
                    normal =
                    {
                        textColor = editorMiniButtonLeft.active.textColor,
                        background = editorMiniButtonLeft.active.background
                    }
                };
                return guiStyle;
            }
        }
    }
}