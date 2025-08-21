/*
<copyright file="BGMergePartitionVerticalDisabled.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergePartitionVerticalDisabled : BGMergeAddonA
    {
        public BGMergePartitionVerticalDisabled(BGRepo repo, BGRepo repo2, BGAddonPartition addon) : base(repo, repo2, addon)
        {
        }

        public override OperationEnum Operation => OperationEnum.Changed;

        public override string Details => "Partition.Vertical disabled";

        public override void Apply() => BGPartitionVerticalStructure.Delete(Repo);
    }
}