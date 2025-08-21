/*
<copyright file="BGAddonManagerModding.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGAddonManagerModding : BGAddonManagerA
    {
        public override BGView GetView()
        {
            return new BGPaneModding();
        }

        public override void OnBeforeSave()
        {
            var addon = BGRepo.I.Addons.Get<BGAddonModding>();
            if (addon != null && addon.EnableCellProtection)
            {
                var dataProtection = addon.RepoProtection;
                dataProtection?.Trim();
            }
        }

        public static BGModdingRepoProtection RepoProtection
        {
            get
            {
                BGModdingRepoProtection repoProtection = null;
                if (BGDeltaManager.IndicatorOn)
                {
                    var moddingAddon = BGRepo.I.Addons.Get<BGAddonModding>();
                    if (moddingAddon != null) repoProtection = moddingAddon.RepoProtection;
                }

                return repoProtection;
            }
        }
    }
}