/*
<copyright file="BGMergerPartition.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergerPartition : BGCustomMergerI
    {
        public void Check(BGCustomMergerProcessContext context)
        {
        }

        public void Process(BGCustomMergerProcessContext context)
        {
            var repo0 = context.repo0;
            var repo1 = context.repo1;
            var repo2 = context.repo2;
            var result = context.result;
            var changes = result.changes;

            var addon0 = repo0?.Addons.Get<BGAddonPartition>();
            var addon1 = repo1.Addons.Get<BGAddonPartition>();
            var addon2 = repo2.Addons.Get<BGAddonPartition>();
            if (addon1 == null && addon2 == null) return;
            if (addon1 == null || addon2 == null)
            {
                //added or deleted
                RemovePartitionData(result.changes);

                var addonAdded = new BGMergePartitionAdded(repo1, repo2, addon2);
                var addonDeleted = new BGMergePartitionDeleted(repo1, repo2, addon1);
                if (repo0 == null)
                {
                    if (addon1 == null) changes.Insert(0, addonAdded);
                    else changes.Insert(0, addonDeleted);
                }
                else
                {
                    if (addon1 == null && addon0 == null) changes.Insert(0, addonAdded);
                    else if (addon1 != null && addon0 != null) changes.Insert(0, addonDeleted);
                }
            }
            else
            {
                //both exist, now need to check if tables are created
                bool zHEnabled = addon0 != null && repo0.HasMeta(BGAddonPartition.PartitionMetaName);
                bool zVEnabled = addon0 != null && repo0.HasMeta(BGAddonPartition.PartitionVerticalMetaName);
                var horizontalEnabled1 = repo1.HasMeta(BGAddonPartition.PartitionMetaName);
                var horizontalEnabled2 = repo2.HasMeta(BGAddonPartition.PartitionMetaName);
                var verticalEnabled1 = repo1.HasMeta(BGAddonPartition.PartitionVerticalMetaName);
                var verticalEnabled2 = repo2.HasMeta(BGAddonPartition.PartitionVerticalMetaName);
                var hDisabled = new BGMergePartitionHorizontalDisabled(repo1, repo2, addon1);
                var hEnabled = new BGMergePartitionHorizontalEnabled(repo1, repo2, addon1);
                var vEnabled = new BGMergePartitionVerticalEnabled(repo1, repo2, addon1);
                var vDisabled = new BGMergePartitionVerticalDisabled(repo1, repo2, addon1);
                if (repo0 == null)
                {
                    if (horizontalEnabled1 != horizontalEnabled2)
                    {
                        if (horizontalEnabled1) changes.Insert(0, hDisabled);
                        else changes.Insert(0, hEnabled);
                    }

                    if (verticalEnabled1 != verticalEnabled2)
                    {
                        if (verticalEnabled1) changes.Insert(0, vDisabled);
                        else changes.Insert(0, vEnabled);
                    }
                }
                else
                {
                    if (horizontalEnabled1 != horizontalEnabled2)
                    {
                        if (horizontalEnabled1)
                        {
                            if (addon0 == null) result.AddConflict(new BGMergePartitionConflict(hDisabled));
                            else
                            {
                                if (zHEnabled) changes.Insert(0, hDisabled);
                                else result.AddLocal(hEnabled);
                            }
                        }
                        else
                        {
                            if (addon0 == null) result.AddConflict(new BGMergePartitionConflict(hEnabled));
                            else
                            {
                                if (zHEnabled) result.AddLocal(hDisabled);
                                else changes.Insert(0, hEnabled);
                            }
                        }
                    }                    
                    if (verticalEnabled1 != verticalEnabled2)
                    {
                        if (verticalEnabled1)
                        {
                            if (addon0 == null) result.AddConflict(new BGMergePartitionConflict(vDisabled));
                            else
                            {
                                if (zVEnabled) changes.Insert(0, vDisabled);
                                else result.AddLocal(vEnabled);
                            }
                        }
                        else
                        {
                            if (addon0 == null) result.AddConflict(new BGMergePartitionConflict(vEnabled));
                            else
                            {
                                if (zVEnabled) result.AddLocal(vDisabled);
                                else changes.Insert(0, vEnabled);
                            }
                        }
                    }
                }
            }
        }

        private void RemovePartitionData(List<BGMergeModelA> result)
        {
            for (var i = result.Count - 1; i >= 0; i--)
            {
                var model = result[i];
                if (model is BGMergeAddonA mergeAddonA && mergeAddonA.Addon is BGAddonPartition) result.RemoveAt(i);
            }
        }

        public void OnSave(string path, BGRepo repo)
        {
        }

        public void OnLoad(BGRepo repo)
        {
        }

        internal static void Clone(BGMetaEntity meta, BGRepo repo)
        {
            meta.CloneTo(repo, null, null, true);
            meta.ForEachField(field =>
            {
                var nestedField = (BGFieldNested)field;
                Clone(nestedField.NestedMeta, repo);
            }, field => field is BGFieldNested);
        }
    }
}