/*
<copyright file="BGRuntimeEntityToolExcelImport.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase
{
    public class BGRuntimeEntityToolExcelImport : BGRuntimeEntityTool
    {
        public override string Name => "Import to Excel";

        public override bool Enabled => IntegrationExcelImportExport.Enabled;

        public override void OnChoose()
        {
            IntegrationExcelImportExport.Import();
            BGRuntimeDialog.Info("Imported");
        }
        public override void Init() => IntegrationExcelImportExport.Inited = false;
        public override bool IsHidden(BGRuntimeEditorHideGui hideGui) => hideGui.HideExcelImportButton;
    }
}