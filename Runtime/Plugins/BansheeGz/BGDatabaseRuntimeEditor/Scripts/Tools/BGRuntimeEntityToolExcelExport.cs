/*
<copyright file="BGRuntimeEntityToolExcelExport.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public class BGRuntimeEntityToolExcelExport : BGRuntimeEntityTool
    {
        public override string Name => "Export to Excel";

        public override bool Enabled => IntegrationExcelImportExport.Enabled;

        public override void OnChoose()
        {
            IntegrationExcelImportExport.Export();
            BGRuntimeDialog.Info("Exported");
        }

        public override void Init() => IntegrationExcelImportExport.Inited = false;

        public override bool IsHidden(BGRuntimeEditorHideGui hideGui) => hideGui.HideExcelExportButton;
    }
}