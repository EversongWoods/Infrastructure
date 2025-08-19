/*
<copyright file="BGPaneSaveLoad.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneSaveLoad : BGAddonPane<BGAddonSaveLoad>
    {
        protected override string Description => "Addon adds support for saving and loading some Repo data at playmode";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/SaveLoad/";


        private BGMergeSettingsEntityEditor mergeSettingsEditor;

        public BGPaneSaveLoad()
        {
            if (!enabled) return;

            // var addon = repo.Addons.Get<BGAddonSaveLoad>();
            // mergeSettingsEditor = new BGMergeSettingsEntityEditor(addon.MergeSettings);
        }

        //================================================================================================
        //                                              Enable
        //================================================================================================

        //================================================================================================
        //                                              Disable
        //================================================================================================
        protected override bool Disable()
        {
            if (mergeSettingsEditor != null)
            {
                var addon = Repo.Addons.Get<BGAddonSaveLoad>();
                if (addon?.MergeSettings != null)
                {
                    addon.MergeSettings.ForEachSetting(settings => settings.OnChange -= SettingsChanged);
                    addon.MergeSettings.ForEachSetting(settings => settings.OnChange -= SettingsChanged);
                }
            }

            mergeSettingsEditor = null;
            return true;
        }


        //================================================================================================
        //                                              Gui
        //================================================================================================

        protected override void GuiEnabled(BGAddonSaveLoad addon)
        {
            if (mergeSettingsEditor == null)
            {
                var mergeSettings = Repo.Addons.Get<BGAddonSaveLoad>().MergeSettings;
                mergeSettingsEditor = new BGMergeSettingsEntityEditor(mergeSettings);
                mergeSettings.ForEachSetting(settings => settings.OnChange += SettingsChanged);
                mergeSettings.ForEachSetting(settings => settings.OnChange += SettingsChanged);
            }

            mergeSettingsEditor.Gui();
        }

        private void SettingsChanged()
        {
            Repo.Events.FireAnyChange();
        }
    }
}