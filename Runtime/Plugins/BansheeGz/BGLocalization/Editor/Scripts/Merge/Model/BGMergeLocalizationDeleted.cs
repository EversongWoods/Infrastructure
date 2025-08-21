/*
<copyright file="BGMergeLocalizationDeleted.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeLocalizationDeleted : BGMergeAddonA
    {
        public BGMergeLocalizationDeleted(BGRepo repo, BGRepo repo2, BGAddonLocalization addon) : base(repo, repo2, addon)
        {
        }

        public override OperationEnum Operation => OperationEnum.Deleted;

        public override void Apply()
        {
            Repo.Addons.Remove<BGAddonLocalization>();
        }
    }
}