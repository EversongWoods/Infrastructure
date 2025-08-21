/*
<copyright file="BGRuntimeEntityToolSave.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System.IO;

namespace Origine.BGDatabase
{
    public class BGRuntimeEntityToolSave : BGRuntimeEntityToolSaveLoadA
    {
        public override string Name => "Save";

        public override void OnChoose()
        {
            FilePopup("Save", () =>
            {
                if (string.IsNullOrEmpty(Path)) BGRuntimeDialog.Info("Path is not set");
                else if (!Directory.Exists(System.IO.Path.GetDirectoryName(Path))) BGRuntimeDialog.Info("Folder for the file does not exist");
                else
                {
                    BGRuntimeUtility.Try(() =>
                    {
                        File.WriteAllBytes(Path, BGRepo.I.Save());
                        BGRuntimeDialog.Info("File is saved");
                    });
                }
            }, () =>
            {
                if (IntegrationSimpleFileBrowser.Enabled)
                {
                    IntegrationSimpleFileBrowser.SaveDialog();
                }
            });
        }
        public override bool IsHidden(BGRuntimeEditorHideGui hideGui) => hideGui.HideSaveButton;
    }
}