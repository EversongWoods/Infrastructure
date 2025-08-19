/*
<copyright file="BGMergeAddonAdded.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeAddonAdded : BGMergeAddonA
    {
        public override OperationEnum Operation => OperationEnum.Added;

        public BGMergeAddonAdded(BGRepo repo, BGRepo repo2, BGAddon addon) : base(repo, repo2, addon)
        {
        }

        public override void Apply()
        {
            Addon.CloneAndAddTo(Repo);
        }
    }
}