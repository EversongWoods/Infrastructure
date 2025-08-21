/*
<copyright file="BGMergePartitionHorizontalEnabled.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergePartitionHorizontalEnabled : BGMergeAddonA
    {
        public BGMergePartitionHorizontalEnabled(BGRepo repo, BGRepo repo2, BGAddonPartition addon) : base(repo, repo2, addon)
        {
        }

        public override OperationEnum Operation => OperationEnum.Changed;

        public override string Details => "Partition.Horizontal enabled";

        public override void Apply() => BGMergerPartition.Clone(Repo2.GetMeta(BGAddonPartition.PartitionMetaName), Repo);
    }
}