using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSyncHeaderRowConfigEditor
    {
        private HeaderRowConfigTable table;
        public event Action OnChange;

        public void Gui(BGSyncHeaderRowConfig config, bool enabled, Action<bool> setter)
        {
            BGEditorUtility.Toggle("Enable", enabled, setter);
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Status: ");
                if (!enabled || config == null) BGEditorUtility.Label("Disabled");
                else BGEditorUtility.Label("Ok! " + " (metas with custom settings=" + config.CountMetas + ")");

                BGEditorUtility.Label(new GUIContent(" [hover mouse over to view DESCRIPTION]", "Header rows config allows to define the row for the header row. " +
                                                                                                "The header row is the row with field names. " +
                                                                                                "By default the header row is located at row # 1"));
                GUILayout.FlexibleSpace();
            });
            if (enabled)
            {
                if (table == null)
                {
                    table = new HeaderRowConfigTable(this, config);
                    table.HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 6;
                }

                table.config = config;
                table.Gui();
            }
        }

        private void FireEvent()
        {
            OnChange?.Invoke();
            BGSettingsEditor.FireChange();
        }

        private class HeaderRowConfigTable : BGTableView<BGMetaEntity>
        {
            private float metaWidth = 150;
            private float overrideWidth = 100;
            private float headerRowPositionWidth = 150;

            public BGSyncHeaderRowConfig config;
            private readonly BGSyncHeaderRowConfigEditor editor;

            public HeaderRowConfigTable(BGSyncHeaderRowConfigEditor editor, BGSyncHeaderRowConfig config) : base(null, null)
            {
                this.editor = editor;
                this.config = config;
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
                Add(new ColumnInt("Header row position", 
                    meta => config.GetHeaderRowPosition(meta.Id),
                    (meta, pos) =>
                    {
                        config.SetHeaderRowPosition(meta.Id, pos);
                        FireEvent();
                    })
                {
                    GetWidth = () => headerRowPositionWidth,
                    SetWidth = width => headerRowPositionWidth = width,
                    IsDisabled = meta => !config.HasMetaConfig(meta.Id)
                });
            }
            private void FireEvent()
            {
                editor.OnChange?.Invoke();
                BGSettingsEditor.FireChange();
            }
        }
    }
}