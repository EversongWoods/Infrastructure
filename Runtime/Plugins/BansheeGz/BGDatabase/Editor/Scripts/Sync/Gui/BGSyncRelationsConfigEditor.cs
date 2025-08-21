/*
<copyright file="BGSyncRelationsConfigEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSyncRelationsConfigEditor
    {
        private const string IdColumn = "Default (_id column)";

        public event Action OnChange;

        private RelationsConfigTable table;

        private readonly bool forEditor;

        public BGSyncRelationsConfigEditor(bool forEditor)
        {
            this.forEditor = forEditor;
        }

        public void Gui(BGSyncRelationsConfig config, BGSyncIdConfig idConfig, bool enabled, Action<bool> setter)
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

                BGEditorUtility.Label(new GUIContent(" [hover mouse over to view DESCRIPTION]", "References config allows to define how referential fields (relations) are serialized to/from Excel/GoogleSheets cells. " +
                                                                "We recommend to use default mapping, by row's ID. " +
                                                                "Config for the particular table allows to override how relations values, referencing this table is serialized"));
                GUILayout.FlexibleSpace();
            });
            if (enabled)
            {
                var newDefault = EditorGUILayout.Popup("Default method", (int)config.DefaultConfig, new[]
                {
                    "ID column", "name column", "Use setting from 'Rows mapping'"
                }, BGStyle.Editor_MiniPopup);
                if (newDefault != (int)config.DefaultConfig)
                {
                    config.DefaultConfig = (BGSyncRelationsConfig.DefaultRelationConfigEnum)newDefault;
                    FireEvent();
                }

                if (table == null)
                {
                    table = new RelationsConfigTable(this, idConfig);
                    if(forEditor) table.HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 6;
                }

                table.config = config;
                table.Gui();
            }
        }

        private void FireEvent()
        {
            OnChange?.Invoke();
            if (forEditor) BGSettingsEditor.FireChange();
        }


        private static List<BGField> GetSupportedFields(BGMetaEntity meta)
        {
            var result = new List<BGField>();
            meta.ForEachField(field => result.Add(field), BGSyncRelationsConfig.IsSupported);
            return result;
        }


        private class RelationsConfigTable : BGTableView<BGMetaEntity>
        {
            private float metaWidth = 150;
            private float idTypeWidth = 200;
            private float overrideWidth = 100;
            private float numberIncomingWidth = 150;

            public BGSyncRelationsConfig config;
            private readonly BGSyncRelationsConfigEditor editor;
            private readonly BGSyncIdConfig idsConfig;

            public RelationsConfigTable(BGSyncRelationsConfigEditor editor, BGSyncIdConfig idsConfig) : base(null, null)
            {
                this.editor = editor;
                this.idsConfig = idsConfig;
                Provider = () => BGRepo.I.FindMetas();
                UseScrollView = false;

                Add(new ColumnString("Meta", meta => meta.Name, null)
                {
                    GetWidth = () => metaWidth,
                    SetWidth = width => metaWidth = width
                });
                Add(new ColumnBool("Override", meta => config.HasMetaConfig(meta.Id), (meta, b) =>
                {
                    if (b) config.EnsureMetaConfig(meta.Id);
                    else config.RemoveMetaSetting(meta.Id);
                })
                {
                    GetWidth = () => overrideWidth,
                    SetWidth = width => overrideWidth = width
                });
                Add(new Column("Referenced by")
                {
                    GetWidth = () => idTypeWidth,
                    SetWidth = width => idTypeWidth = width,
                    IsDisabled = meta => !config.HasMetaConfig(meta.Id),
                    Gui = (meta, context) =>
                    {
                        var metaConfig = config.GetMetaConfig(meta.Id);
                        if (metaConfig == null)
                        {
                            string label = "Default (_id column)";
                            switch (config.DefaultConfig)
                            {
                                case BGSyncRelationsConfig.DefaultRelationConfigEnum.Name:
                                    label = "Field [name]";
                                    break;
                                case BGSyncRelationsConfig.DefaultRelationConfigEnum.IdConfig:
                                    var idConfig = idsConfig?.GetMetaConfig(meta.Id);
                                    if (idConfig != null)
                                    {
                                        if (idConfig.configType == BGSyncIdConfig.IdConfigEnum.Field)
                                        {
                                            var idField = meta.GetField(idConfig.FieldId, false);
                                            if (idField != null) label = "Field [" + idField.Name + "]";
                                        }
                                    }

                                    break;
                            }

                            GUILayout.Label(label, BGStyle.CellLB, context.Options);
                        }
                        else
                        {
                            var type = metaConfig?.configType ?? BGSyncRelationsConfig.RelationConfigEnum.IdColumn;
                            string message = null;
                            BGField field = null;
                            switch (type)
                            {
                                case BGSyncRelationsConfig.RelationConfigEnum.IdColumn:
                                    message = IdColumn;
                                    break;
                                case BGSyncRelationsConfig.RelationConfigEnum.Field:
                                    field = meta.GetField(metaConfig.FieldId, false);
                                    if (field == null || !BGSyncRelationsConfig.IsSupported(field))
                                    {
                                        message = IdColumn;
                                        field = null;
                                    }
                                    else message = "Field [" + field.Name + "]";

                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException("configType", "Unknown BGSyncRelationsConfig.RelationConfigEnum value");
                            }

                            if (!GUILayout.Button(message, IdColumn.Equals(message) ? BGStyle.CellButtonNoValue : BGStyle.CellButton, context.Options)) return;

                            // var options = new List<string>() { IdColumn};
                            var fields = GetSupportedFields(meta);
                            var menu = new GenericMenu();
                            menu.AddItem(new GUIContent(IdColumn), message.Equals(IdColumn), () => Set(meta, BGSyncRelationsConfig.RelationConfigEnum.IdColumn, null));
                            foreach (var f in fields)
                                menu.AddItem(new GUIContent("Field [" + f.Name + "] as ID"), Equals(field, f), () => Set(meta, BGSyncRelationsConfig.RelationConfigEnum.Field, f));

                            menu.ShowAsContext();
                        }
                    }
                });
                Add(new ColumnInt("# of incoming relations", meta => meta.RelationsInbound.Count)
                {
                    GetWidth = () => numberIncomingWidth,
                    SetWidth = width => numberIncomingWidth = width,
                    IsDisabled = meta => true
                });
            }

            private void Set(BGMetaEntity meta, BGSyncRelationsConfig.RelationConfigEnum mode, BGField field)
            {
                switch (mode)
                {
                    case BGSyncRelationsConfig.RelationConfigEnum.IdColumn:
                        config.RemoveMetaSetting(meta.Id);
                        break;
                    case BGSyncRelationsConfig.RelationConfigEnum.Field:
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