/*
<copyright file="BGPaneDsExcel.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [DS(DataSourceType = typeof(BGDsExcel))]
    public partial class BGPaneDsExcel : BGPaneDsFileBased
    {
        private readonly BGSyncNameMapConfigEditor nameMapConfigEditor = new BGSyncNameMapConfigEditor(true);
        private readonly BGSyncIdConfigEditor idConfigEditor = new BGSyncIdConfigEditor(true);
        private readonly BGSyncRelationsConfigEditor relationsEditor = new BGSyncRelationsConfigEditor(true);
        private BGSyncDisabledConfigEditor disabledConfigEditor;

        private BGTabbedViewCompact tabbedView;

        public override string FileDialogTitle => "Choose Excel file";

        public override string FileExtension
        {
            get
            {
                if (Application.platform == RuntimePlatform.WindowsEditor) return "xls,xlsx";
                return "";
            }
        }

        public override string DefaultExtension => "xls";

        public override void Gui()
        {
            if (OpenDataWizard == null) OpenDataWizard = () => BGImportStructureWizard.Open(DataSource as BGDsExcel, null, false);
            var ds = DataSource as BGDsExcel;

            if (tabbedView == null)
            {
                var dataSource = ((BGDsExcel)DataSource);
                disabledConfigEditor = new BGSyncDisabledConfigEditor(dataSource.DisabledConfig ?? (dataSource.DisabledConfig = new BGSyncDisabledConfig()), BGSettingsEditor.FireChange);
                tabbedView = new BGTabbedViewCompact(new[] { "Main parameters", "JSON view", "Names mappings", "Rows mappings", "References", "Disabled" },
                    new BGView[]
                    {
                        new DefaultView(() =>
                        {
                            base.Gui();
                        }),
                        GetJsonView(ds),
                        new DefaultView(() =>
                        {
                            if (ds.NameMapConfigEnabled && ds.NameMapConfig == null) ds.NameMapConfig = new BGSyncNameMapConfig();
                            nameMapConfigEditor.Gui(ds.NameMapConfig, ds.NameMapConfigEnabled, b =>
                            {
                                ds.NameMapConfigEnabled = b;
                                BGSettingsEditor.FireChange();
                            });
                        }),
                        new DefaultView(() =>
                        {
                            idConfigEditor.Gui(ds.IdConfig, ds.IdConfigEnabled, b =>
                            {
                                ds.IdConfigEnabled = b;
                                if (ds.IdConfigEnabled && ds.IdConfig == null) ds.IdConfig = new BGSyncIdConfig();
                                BGSettingsEditor.FireChange();
                                BGEditorUtility.ExitGui();
                            });
                        }),
                        new DefaultView(() =>
                        {
                            relationsEditor.Gui(ds.RelationsConfig, ds.IdConfig, ds.RelationsConfigEnabled, b =>
                            {
                                ds.RelationsConfigEnabled = b;
                                if (ds.RelationsConfigEnabled && ds.RelationsConfig == null) ds.RelationsConfig = new BGSyncRelationsConfig();
                                BGSettingsEditor.FireChange();
                                BGEditorUtility.ExitGui();
                            });
                        }),
                        new DefaultView(() =>
                        {
                            disabledConfigEditor.Gui();
                        })
                    }
                );
            }

            GUILayout.Space(6);
            tabbedView.Gui();
        }
    }
}