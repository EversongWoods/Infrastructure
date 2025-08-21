/*
<copyright file="BGMergeAddonDeleted.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeAddonDeleted : BGMergeAddonA
    {
        public override OperationEnum Operation => OperationEnum.Deleted;

        public BGMergeAddonDeleted(BGRepo repo, BGRepo repo2, BGAddon addon) : base(repo, repo2, addon)
        {
        }

        public override void Apply()
        {
            Repo.Addons.Remove(Addon.GetType());
        }
    }
}