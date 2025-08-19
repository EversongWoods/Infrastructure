/*
<copyright file="BGSettingsSaver.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSettingsSaver : BGSaverA
    {
        public BGSettingsSaver(Action refresh) : base(refresh)
        {
        }

        protected override float Delay => BGEditorPrefs.SettingsAutosaveDelay;

        public override bool Autosave => BGEditorPrefs.SettingsAutosave;

        public void Attach()
        {
            BGSettingsEditor.OnChange += SaveRequest;
        }

        public void Detach()
        {
            BGSettingsEditor.OnChange -= SaveRequest;
            if (SaveInProgress) ForceSave();
        }

        public override void Save()
        {
            base.Save();
            BGSettingsEditor.Save();
        }
    }
}