/*
<copyright file="BGMergePartitionDeleted.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergePartitionDeleted : BGMergeAddonA
    {
        public BGMergePartitionDeleted(BGRepo repo, BGRepo repo2, BGAddonPartition addon) : base(repo, repo2, addon)
        {
        }

        public override OperationEnum Operation => OperationEnum.Deleted;

        public override void Apply() => Repo.Addons.Remove<BGAddonPartition>();
    }
}