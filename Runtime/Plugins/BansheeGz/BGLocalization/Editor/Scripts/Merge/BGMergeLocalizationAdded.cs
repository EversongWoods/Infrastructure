/*
<copyright file="BGMergeLocalizationAdded.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeLocalizationAdded : BGMergeAddonA
    {
        public BGMergeLocalizationAdded(BGRepo repo, BGRepo repo2, BGAddonLocalization addon) : base(repo, repo2, addon)
        {
        }

        public override OperationEnum Operation => OperationEnum.Added;

        public override void Apply()
        {
            var addon = new BGAddonLocalization();
            addon.OnBeforeAdd(Repo);
            Repo.Addons.Add(addon);
        }
    }
}