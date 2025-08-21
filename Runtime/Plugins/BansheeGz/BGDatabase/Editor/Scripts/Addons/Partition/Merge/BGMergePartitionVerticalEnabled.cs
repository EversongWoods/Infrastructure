/*
<copyright file="BGMergePartitionVerticalEnabled.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergePartitionVerticalEnabled : BGMergeAddonA
    {
        public BGMergePartitionVerticalEnabled(BGRepo repo, BGRepo repo2, BGAddonPartition addon) : base(repo, repo2, addon)
        {
        }

        public override OperationEnum Operation => OperationEnum.Changed;

        public override string Details => "Partition.Vertical enabled";

        public override void Apply() => BGMergerPartition.Clone(Repo2.GetMeta(BGAddonPartition.PartitionVerticalMetaName), Repo);
    }
}