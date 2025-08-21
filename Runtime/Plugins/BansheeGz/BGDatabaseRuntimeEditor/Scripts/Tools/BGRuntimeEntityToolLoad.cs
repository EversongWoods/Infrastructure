/*
<copyright file="BGRuntimeEntityToolLoad.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System.IO;

namespace Origine.BGDatabase
{
    public class BGRuntimeEntityToolLoad : BGRuntimeEntityToolSaveLoadA
    {

        public override string Name => "Load";

        public override void OnChoose()
        {
            FilePopup("Load", () =>
            {
                if (string.IsNullOrEmpty(Path)) BGRuntimeDialog.Info("Path is not set");
                else if (!File.Exists(Path)) BGRuntimeDialog.Info("File does not exist");
                else
                {
                    BGRuntimeUtility.Try(() =>
                    {
                        BGRepo.I.Load(File.ReadAllBytes(Path));
                        BGRuntimeDialog.Info("File is loaded");
                    });
                }
            }, () =>
            {
                if (IntegrationSimpleFileBrowser.Enabled)
                {
                    IntegrationSimpleFileBrowser.LoadDialog();
                }
            });
        }
        
        public override bool IsHidden(BGRuntimeEditorHideGui hideGui) => hideGui.HideLoadButton;
    }
}