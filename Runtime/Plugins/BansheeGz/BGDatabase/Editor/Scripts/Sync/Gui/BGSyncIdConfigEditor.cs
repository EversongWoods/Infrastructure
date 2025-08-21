/*
<copyright file="BGSyncIdConfigEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSyncIdConfigEditor
    {
        private const string IdColumn = "Default (_id column)";
        private const string NoId = "No ID (merging is disabled)";
        private const string Index = "Row position (index) as ID";

        public event Action OnChange;

        private IdConfigTable table;

        private readonly bool forEditor;

        public BGSyncIdConfigEditor(bool forEditor)
        {
            this.forEditor = forEditor;
        }

        public void Gui(BGSyncIdConfig config, bool enabled, Action<bool> setter)
        {
            BGEditorUtility.Toggle("Enable", enabled, setter);
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Status: ");
                if (!enabled || config == null) BGEditorUtility.Label("Disabled");
                else
                {
                    var error = config.GetError(BGRepo.I);
                    if (error != null) GUILayout.Label("Error: " + error, BGStyle.Attention);
                    else BGEditorUtility.Label("Ok! " + " (metas with custom settings=" + config.CountMetas + ")");
                }
                BGEditorUtility.Label(new GUIContent(" [hover mouse over to view DESCRIPTION]", "Rows mapping config allows to use different strategies for maintaining a link between database rows and Excel/GoogleSheets rows"));
                GUILayout.FlexibleSpace();
            });
            if (!enabled) return;
            
            if (table == null)
            {
                table = new IdConfigTable(this);
                if (forEditor)
                {
                    table.HeightProvider =  () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 6;
                }
            }
            table.config = config;
            table.Gui();
        }

        private static List<BGField> GetSupportedFields(BGMetaEntity meta)
        {
            var result = new List<BGField>();
            meta.ForEachField(field => result.Add(field), BGSyncIdConfig.IsSupported);
            return result;
        }


        private class IdConfigTable : BGTableView<BGMetaEntity>
        {
            private float metaWidth = 200;
            private float idTypeWidth = 300;

            public BGSyncIdConfig config;
            private readonly BGSyncIdConfigEditor editor;

            public IdConfigTable(BGSyncIdConfigEditor editor) : base(null, null)
            {
                this.editor = editor;
                Provider = () => BGRepo.I.FindMetas();
                UseScrollView = false;

                Add(new ColumnString("Meta", meta => meta.Name, null)
                {
                    GetWidth = () => metaWidth,
                    SetWidth = width => metaWidth = width
                });
                Add(new Column("Rows mapping type")
                {
                    GetWidth = () => idTypeWidth,
                    SetWidth = width => idTypeWidth = width,
                    Gui = (meta, context) =>
                    {
                        var metaConfig = config.GetMetaConfig(meta.Id);
                        var type = metaConfig?.configType ?? BGSyncIdConfig.IdConfigEnum.IdColumn;
                        string message = null;
                        BGField field = null;
                        switch (type)
                        {
                            case BGSyncIdConfig.IdConfigEnum.IdColumn:
                                message = IdColumn;
                                break;
                            case BGSyncIdConfig.IdConfigEnum.NoId:
                                message = NoId;
                                break;
                            case BGSyncIdConfig.IdConfigEnum.Index:
                                message = Index;
                                break;
                            case BGSyncIdConfig.IdConfigEnum.Field:
                                field = meta.GetField(metaConfig.FieldId, false);
                                if (field == null || !BGSyncIdConfig.IsSupported(field))
                                {
                                    message = IdColumn;
                                    field = null;
                                }
                                else message = "Field [" + field.Name + "]";

                                break;
                            default:
                                throw new ArgumentOutOfRangeException("configType", "Unknown BGSyncIdConfig.IdConfigEnum value");
                        }

                        if (!GUILayout.Button(message, IdColumn.Equals(message) ? BGStyle.CellButtonNoValue : BGStyle.CellButton, context.Options)) return;

                        // var options = new List<string>() { IdColumn, NoId, Index };
                        var fields = GetSupportedFields(meta);
                        var menu = new GenericMenu();
                        menu.AddItem(new GUIContent(IdColumn), message.Equals(IdColumn), () => Set(meta, BGSyncIdConfig.IdConfigEnum.IdColumn, null));
                        menu.AddItem(new GUIContent(NoId), message.Equals(NoId), () => Set(meta, BGSyncIdConfig.IdConfigEnum.NoId, null));
                        menu.AddItem(new GUIContent(Index), message.Equals(Index), () => Set(meta, BGSyncIdConfig.IdConfigEnum.Index, null));
                        foreach (var f in fields) menu.AddItem(new GUIContent("Field [" + f.Name + "] as ID"), Equals(field, f), () => Set(meta, BGSyncIdConfig.IdConfigEnum.Field, f));

                        menu.ShowAsContext();
                    }
                });
            }

            private void Set(BGMetaEntity meta, BGSyncIdConfig.IdConfigEnum mode, BGField field)
            {
                switch (mode)
                {
                    case BGSyncIdConfig.IdConfigEnum.IdColumn:
                        config.RemoveMetaSetting(meta.Id);
                        break;
                    case BGSyncIdConfig.IdConfigEnum.Index:
                    case BGSyncIdConfig.IdConfigEnum.NoId:
                        config.EnsureMetaConfig(meta.Id).configType = mode;
                        break;
                    case BGSyncIdConfig.IdConfigEnum.Field:
                        var idConfigMeta = config.EnsureMetaConfig(meta.Id);
                        idConfigMeta.configType = mode;
                        idConfigMeta.fieldIdStr = field.Id.ToString();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
                }

                FireEvent();
            }

            private void FireEvent()
            {
                editor.OnChange?.Invoke();
                if (editor.forEditor) BGSettingsEditor.FireChange();
            }
        }
    }
}