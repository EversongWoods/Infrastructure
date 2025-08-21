/*
<copyright file="BGPaneDsExcel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [DS(DataSourceType = typeof(BGDsExcel))]
    public partial class BGPaneDsExcel : BGPaneDsFileBased
    {
        private readonly BGSyncAssetsConfigEditor assetsConfigEditor = new BGSyncAssetsConfigEditor();
        private BGSyncDisabledConfigEditor disabledConfigEditor;

        private BGTabbedViewCompact tabbedView;

        public override string FileDialogTitle => "Choose Excel file";

        public override string FileExtension => Application.platform == RuntimePlatform.WindowsEditor ? "xls,xlsx" : "";

        public override string DefaultExtension => "xls";

        public override void Gui()
        {
            if (OpenDataWizard == null) OpenDataWizard = () => BGImportStructureWizard.Open(DataSource as BGDsExcel, null, false);
            var ds = DataSource as BGDsExcel;

            if (tabbedView == null)
            {
                var dataSource = ((BGDsExcel)DataSource);
                disabledConfigEditor = new BGSyncDisabledConfigEditor(dataSource.DisabledConfig ?? (dataSource.DisabledConfig = new BGSyncDisabledConfig()), BGSettingsEditor.FireChange);
                
                tabbedView = new BGTabbedViewCompact(new[] { "Main", "JSON view", "Mappings", "Disabled", "Images", "Misc" },
                    new BGView[]
                    {
                        new DefaultView(() => base.Gui()),
                        GetJsonView(ds),
                        new BGPaneDsExcelMappings(ds),
                        new DefaultView(() => disabledConfigEditor.Gui()),
                        new DefaultView(() => assetsConfigEditor.Gui(ds.AssetsConfig, ds.AssetsConfigEnabled, ds.Path, b =>
                        {
                            ds.AssetsConfigEnabled = b;
                            if (ds.AssetsConfigEnabled && ds.AssetsConfig == null) ds.AssetsConfig = new BGSyncAssetsConfig();
                            BGSettingsEditor.FireChange();
                            BGEditorUtility.ExitGui();
                        })),
                        new BGPaneDsExcelMisc(ds)
                    }
                )
                {
                    ExpandHeight = true
                };
            }

            GUILayout.Space(6);
            tabbedView.Gui();
        }
    }
}