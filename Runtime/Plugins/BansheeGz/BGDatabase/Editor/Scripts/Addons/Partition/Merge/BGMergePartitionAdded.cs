/*
<copyright file="BGMergePartitionAdded.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergePartitionAdded : BGMergeAddonA
    {
        public BGMergePartitionAdded(BGRepo repo, BGRepo repo2, BGAddonPartition addon) : base(repo, repo2, addon)
        {
        }

        public override OperationEnum Operation => OperationEnum.Added;

        public override void Apply()
        {
            var addon = new BGAddonPartition();
            // addon.OnBeforeAdd(Repo);

            //try to keep IDs
            var hPartitionMeta = Repo2.GetMeta(BGAddonPartition.PartitionMetaName);
            if (hPartitionMeta != null) CanAdd(hPartitionMeta);

            var vPartitionMeta = Repo2.GetMeta(BGAddonPartition.PartitionVerticalMetaName);
            if (vPartitionMeta != null) CanAdd(vPartitionMeta);

            if (hPartitionMeta != null) BGMergerPartition.Clone(hPartitionMeta, Repo);
            if (vPartitionMeta != null) BGMergerPartition.Clone(vPartitionMeta, Repo);

            Repo.Addons.Add(addon);
        }

        private void CanAdd(BGMetaEntity meta)
        {
            if (Repo.HasMeta(meta.Name)) throw new BGException("Can not activate addon: meta with name $ already exists! Please rename this meta before enabling partition addon", meta.Name);
            meta.ForEachField(field =>
            {
                var nestedField = (BGFieldNested)field;
                CanAdd(nestedField.NestedMeta);
            }, field => field is BGFieldNested);
        }

    }
}