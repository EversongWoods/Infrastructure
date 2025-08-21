/*
<copyright file="BGSettingsViewTranslation.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSettingsViewTranslation : BGSettingsViewA
    {
        public override string Name => "Translation";

        public override int Order => 1000;

        private BGScrollView.DefaultScrollView scrollView;
        public override void Gui()
        {
            var addon = BGRepo.I.Addons.Get<BGAddonLocalization>();
            if (addon == null)
            {
                BGEditorUtility.HelpBox("Localization addon is not enabled", MessageType.Error);
                return;
            }

            if (scrollView == null)
            {
                scrollView = new BGScrollView.DefaultScrollView(() =>
                {
                    var services = BGTranslationServiceA.TranslationServices;
                    foreach (var service in services) BGEditorUtility.TabPanel(service.Name, () => service.SettingsViewGui());
                }, false,false);
            }
            scrollView.Gui();
        }
    }
}