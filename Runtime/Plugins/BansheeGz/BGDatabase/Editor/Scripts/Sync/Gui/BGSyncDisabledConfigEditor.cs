/*
<copyright file="BGSyncDisabledConfigEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSyncDisabledConfigEditor
    {
        private readonly BGSyncDisabledConfig config;

        private readonly Action changed;

        // private readonly BGScrollView.DefaultScrollView scrollView;
        private readonly MetasTable metasTable;
        private readonly List<FieldsTable> fieldsTables = new List<FieldsTable>();

        private string newTableName;

        public BGSyncDisabledConfigEditor(BGSyncDisabledConfig config, Action changed)
        {
            this.config = config;
            this.changed = changed;
            // scrollView = new BGScrollView.DefaultScrollView(ShowTables);
            metasTable = new MetasTable(this, config);

            UpdateTables(false);
        }

        private void UpdateTables(bool exitGui = true)
        {
            fieldsTables.Clear();
            if (config.IgnoreFields != null)
            {
                for (var i = 0; i < config.IgnoreFields.Count; i++)
                {
                    var ignoreField = config.IgnoreFields[i];
                    var table = new FieldsTable(this, i, ignoreField);
                    fieldsTables.Add(table);
                }
            }

            if (exitGui) GUIUtility.ExitGUI();
        }

        private void ShowTables()
        {
            CheckForUpdates();
            metasTable.Gui();
            GUILayout.Space(8);
            BGEditorUtility.Horizontal(() =>
            {
                newTableName = GUILayout.TextField(newTableName ?? "", BGStyle.Editor_textField, GUILayout.Width(100));
                if (BGEditorUtility.Button("Add a new table with fields"))
                {
                    BGEditorUtility.ExitIf(string.IsNullOrEmpty(newTableName), "The table name can not be null!");
                    BGEditorUtility.ExitIf(config.HasTableWithFields(newTableName), "The table with such name already exists in config!");
                    if (config.IgnoreFields == null) config.IgnoreFields = new List<BGSyncDisabledConfig.MetaMap>();
                    config.IgnoreFields.Add(new BGSyncDisabledConfig.MetaMap(newTableName));
                    UpdateTables();
                }

                GUILayout.FlexibleSpace();
            });

            foreach (var fieldsTable in fieldsTables)
            {
                fieldsTable.Gui();
                GUILayout.Space(4);
            }
        }

        private void CheckForUpdates()
        {
            if (BGUtil.IsEmpty(config.IgnoreFields))
            {
                if (fieldsTables.Count > 0) UpdateTables();
            }
            else
            {
                if (config.IgnoreFields.Count != fieldsTables.Count) UpdateTables();
                else
                {
                    for (var i = 0; i < fieldsTables.Count; i++)
                    {
                        var fieldTable = fieldsTables[i];
                        if (fieldTable.metaConfig != config.IgnoreFields[i]) UpdateTables();
                    }
                }
            }
        }

        public void Gui()
        {
            BGEditorUtility.HelpBox("Ignored tables/fields config is used by data structure extraction wizard to mark tables or columns which are disabled by default", MessageType.Info);
            // scrollView.Gui();
            ShowTables();
        }

        private class MetasTable : BGTableView<DisabledModel>
        {
            private readonly BGSyncDisabledConfigEditor editor;
            private readonly BGSyncDisabledConfig config;

            public MetasTable(BGSyncDisabledConfigEditor editor, BGSyncDisabledConfig config) : base("Disabled tables", null)
            {
                this.config = config;

                Provider = () =>
                {
                    var tables = config.IgnoreTables;
                    var metaModels = new List<DisabledModel>();
                    if (tables == null) return metaModels;
                    for (var i = 0; i < tables.Count; i++) metaModels.Add(new DisabledModel(i, tables[i]));
                    return metaModels;
                };

                Add(new ColumnString("Name", s => s.Value, (model, s) => config.IgnoreTables[model.Index] = s)
                {
                    GetWidth = () => 300
                });
                Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, model => "", model =>
                {
                    config.IgnoreTables.RemoveAt(model.Index);
                    BGEditorUtility.ResetHotControl();
                    editor.changed?.Invoke();
                })
                {
                    GetWidth = () => BGEditorUtility.MinRowHeight
                });

                OnAdd = () =>
                {
                    if (config.IgnoreTables == null) config.IgnoreTables = new List<string>();
                    config.IgnoreTables.Add("NewTable");
                    editor.changed?.Invoke();
                };
            }
        }

        private class FieldsTable : BGTableView<DisabledModel>
        {
            // private readonly BGSyncDisabledConfig config;
            public readonly BGSyncDisabledConfig.MetaMap metaConfig;
            private readonly BGSyncDisabledConfigEditor editor;
            private readonly int metaIndex;

            public FieldsTable(BGSyncDisabledConfigEditor editor, int metaIndex, BGSyncDisabledConfig.MetaMap metaConfig)
                : base($"Disabled fields for table [{editor.config.IgnoreFields[metaIndex].MetaName}]", null)
            {
                this.metaIndex = metaIndex;
                this.editor = editor;
                this.metaConfig = metaConfig;

                Provider = () =>
                {
                    var fields = metaConfig.Fields;
                    var fieldModels = new List<DisabledModel>();
                    if (fields == null) return fieldModels;
                    for (var i = 0; i < fields.Count; i++) fieldModels.Add(new DisabledModel(i, fields[i]));
                    return fieldModels;
                };

                Add(new ColumnString("Name", s => s.Value, (model, s) =>
                {
                    metaConfig.Fields[model.Index] = s;
                    editor.changed?.Invoke();
                })
                {
                    GetWidth = () => 350
                });
                Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, model => "", model =>
                {
                    metaConfig.Fields.RemoveAt(model.Index);
                    BGEditorUtility.ResetHotControl();
                    editor.changed?.Invoke();
                })
                {
                    GetWidth = () => BGEditorUtility.MinRowHeight
                });

                OnAdd = () =>
                {
                    if (metaConfig.Fields == null) metaConfig.Fields = new List<string>();
                    metaConfig.Fields.Add("NewField");
                    editor.changed?.Invoke();
                };
            }

            protected override void OnHeaderDraw()
            {
                BGEditorUtility.Horizontal(() =>
                {
                    if (GUILayout.Button("Delete", BGStyle.Button, GUILayout.Height(18)))
                    {
                        editor.config.IgnoreFields.RemoveAt(metaIndex);
                        editor.changed?.Invoke();
                        editor.UpdateTables();
                    }

                    if (GUILayout.Button("Change name", BGStyle.Button, GUILayout.Height(18)))
                    {
                        var metaName = editor.config.IgnoreFields[metaIndex].MetaName;
                        BGPopup.Popup("Change table name", 300, 80, popup =>
                        {
                            metaName = EditorGUILayout.TextField("Table name:", metaName, BGStyle.Editor_textField);
                            if (BGEditorUtility.Button("Change name!"))
                            {
                                BGEditorUtility.ExitIf(string.Equals(editor.config.IgnoreFields[metaIndex].MetaName, metaName), "Name was not changed!");
                                BGEditorUtility.ExitIf(string.IsNullOrEmpty(metaName), "Name can not be empty!");
                                BGEditorUtility.ExitIf(editor.config.HasTableWithFields(metaName), "The table with such name already exists in config!");
                                editor.config.IgnoreFields[metaIndex].MetaName = metaName;
                                editor.changed?.Invoke();
                                popup.Close();
                                editor.UpdateTables();
                            }
                        });
                    }

                    GUILayout.FlexibleSpace();
                });
            }
        }

        private struct DisabledModel
        {
            public readonly int Index;
            public readonly string Value;

            public DisabledModel(int index, string value)
            {
                Index = index;
                Value = value;
            }
        }
    }
}