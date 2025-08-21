/*
<copyright file="BGPaneDsJson.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [DS(DataSourceType = typeof(BGDsJson))]
    public partial class BGPaneDsJson : BGPaneDsFileBased
    {
        public override string FileDialogTitle => "Choose Json file";

        public override string FileExtension => "json";

        public override string DefaultExtension => FileExtension;

        private BGTabbedViewCompact tabbedView;
        private BGJsonMetaTable metasTable;

        protected override void AdditionalGui()
        {
            if (tabbedView == null)
            {
                tabbedView = new BGTabbedViewCompact(new[] { "Main settings", "Advanced settings" }, new BGView[]
                {
                    new DefaultView(MainSettings),
                    new DefaultView(AdvancedSettings)
                }) { ExpandHeight = true };
            }

            GUILayout.Space(4);

            tabbedView.Gui();
        }

        private void MainSettings()
        {
            var ds = (BGDsJson)DataSource;
            EnumField("Format", "JSON format (Compact row-based is recommended)", ds.Format, newValue => ds.Format = newValue);

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Export/import database structure without data:");
                if (BGEditorUtility.Button("Export"))
                {
                    BGEditorUtility.ExitIf(!string.IsNullOrEmpty(DataSource.Error), DataSource.Error);
                    BGEditorUtility.CatchException(() =>
                    {
                        BGJson.Export(BGRepo.I, DataSource.RealPath, new BGJson.ExportRequest
                        {
                            skipData = true,
                            removeSensitive = false,
                            format = ds.Format,
                            mode = BGJsonTransferModeEnum.Full
                        });
                        BGEditorUtility.ExitOk("Exported ok.");
                    });
                }

                if (BGEditorUtility.Button("Import"))
                {
                    BGEditorUtility.ExitIf(!string.IsNullOrEmpty(DataSource.Error), DataSource.Error);
                    BGEditorUtility.ExitIf(!File.Exists(DataSource.RealPath), "File does not exist!");
                    BGEditorUtility.Confirm("WARNING!! Current database data will be lost! Are you sure?", () =>
                    {
                        BGEditorUtility.CatchException(() =>
                        {
                            BGJson.Import(BGRepo.I, DataSource.RealPath, new BGJson.ImportRequest
                            {
                                logger = new BGLogger(),
                                skipData = true,
                                removeSensitive = false,
                                format = ds.Format,
                                mode = BGJsonTransferModeEnum.Full
                            });
                            BGEditorUtility.ExitOk("Imported ok.");
                        });
                    });
                }

                /*
                if (BGEditorUtility.Button(new GUIContent("Print database statistics", "Print the number of rows for each table to the console")))
                {
                    var result = $"=== DB Statistics starts here{Environment.NewLine}";
                    BGRepo.I.ForEachMeta(meta => result += $"Table [{meta.Name}] has {meta.CountEntities} rows.{Environment.NewLine}");
                    result += $"=== DB Statistics ends.{Environment.NewLine}";
                    Debug.Log(result);
                }
                */

                GUILayout.FlexibleSpace();
            });
        }

        private void AdvancedSettings()
        {
            var ds = (BGDsJson)DataSource;

            EnumField("Transfer mode", "It determines what data is included into JSON, 'Full' means all data, including addons, metas, fields and entities, " +
                                       "'EntitiesOnly' means only entities data is included",
                ds.Mode, newValue => ds.Mode = newValue);
            if (ds.Mode == BGJsonTransferModeEnum.EntitiesOnly)
            {
                EnumField("Default metas inclusion", "Are all metas included by default?", ds.Inclusion, newValue => ds.Inclusion = newValue);

                if (metasTable == null) metasTable = new BGJsonMetaTable(ds);
                metasTable.Gui();
            }
        }

        private static void EnumField<T>(string label, string description, T value, Action<T> setter) where T : Enum
        {
            var newValue = (T)EditorGUILayout.EnumPopup(new GUIContent(label, description), value, BGStyle.Editor_MiniPopup);
            if (Equals(value, newValue)) return;

            setter(newValue);
            BGSettingsEditor.FireChange();
        }
    }
}