/*
<copyright file="BGRuntimeEditorHideGui.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    [Serializable]
    public class BGRuntimeEditorHideGui
    {
        public bool HideTools;
        public bool HideBindButton;
        public bool HideExcelExportButton;
        public bool HideExcelImportButton;
        public bool HideLoadButton;
        public bool HideSaveButton;
        public bool HideSaveSettingsButton;
        public bool HideBenchmark = true;
    }
}