namespace Origine.BGDatabase
{
    public class BGRuntimeEntityToolSaveSettings : BGRuntimeEntityTool
    {
        public override string Name => "Save settings";

        public override bool Enabled => Table.context.mode == BGRuntimeDatabaseEditor.SettingsMode.EditorFormat;
        public override void OnChoose()
        {
            if (Table.context.mode == BGRuntimeDatabaseEditor.SettingsMode.Simple) BGRuntimeDialog.Info("'Simple' settings does not support saving");
            else
            {
                BGRuntimeEFSettings.Save(Table.context.file);
                BGRuntimeDialog.Info("Saved.");
            }
        }

        public override bool IsHidden(BGRuntimeEditorHideGui hideGui) => hideGui.HideSaveSettingsButton;
    }
}