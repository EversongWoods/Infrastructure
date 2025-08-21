/*
<copyright file="BGSaveLoadAddonSaveContext.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public class BGSaveLoadAddonSaveContext
    {
        public readonly string ConfigName = BGAddonSaveLoad.DefaultSettingsName;
        public bool FireBeforeSaveEvents = true;
        public bool MergeDataFromMTAddon = true;
        public BGSaveLoadAddonSaveContext()
        {
        }

        public BGSaveLoadAddonSaveContext(string configName)
        {
            ConfigName = configName;
        }
    }
}