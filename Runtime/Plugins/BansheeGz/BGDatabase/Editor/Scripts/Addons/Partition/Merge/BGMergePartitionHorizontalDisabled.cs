/*
<copyright file="BGMergePartitionHorizontalDisabled.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergePartitionHorizontalDisabled : BGMergeAddonA
    {
        public BGMergePartitionHorizontalDisabled(BGRepo repo, BGRepo repo2, BGAddonPartition addon) : base(repo, repo2, addon)
        {
        }

        public override OperationEnum Operation => OperationEnum.Changed;

        public override string Details => "Partition.Horizontal disabled";

        public override void Apply() => Repo.GetMeta(BGAddonPartition.PartitionMetaName).Delete();
    }
}