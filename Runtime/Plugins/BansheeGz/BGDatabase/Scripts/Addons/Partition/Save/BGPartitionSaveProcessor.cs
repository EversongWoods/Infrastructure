/*
<copyright file="BGPartitionSaveProcessor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Processor for creating partitioned data (file path => content)
    /// </summary>
    public class BGPartitionSaveProcessor
    {
        /// <summary>
        /// Provide saved data model (file path => content)
        /// </summary>
        public BGPartitionSaveModel Save(BGPartitionSaveContext context)
        {
            if (Application.isEditor && Application.isPlaying)
                throw new BGException("Saving runtime changes with partitions addon enabled is not supported because it may lead to unexpected results. " +
                                      "You can disable partition addon temporarily in partition addon's settings after exiting play mode");

            // var partitionFilter = context.partitionFilter;
            var partitions = context.partitions;
            var basicPath = context.basicPath;
            var provider = context.provider;
            var partitionAddon = context.partitionAddon;
            partitionAddon.CheckConfig();


            //original repo
            var originalRepo = context.repo;

            //main repo
            var mainRepo = new BGRepo(originalRepo);
            mainRepo.Addons.AddFrom(originalRepo.Addons);
            var format = BGAddonSettings.GetFormat(mainRepo);

            //horizontal partitions
            BGPartitionWrapper[] partitionContexts = null;
            if (partitions != null)
            {
                partitionContexts = new BGPartitionWrapper[partitions.PartitionsCount];
                for (var i = 0; i < partitionContexts.Length; i++)
                {
                    var partition = partitions.Partitions[i];
                    // if (partitionFilter != null && !partitionFilter(partition)) continue;
                    var partitionWrapper = new BGPartitionWrapper(partition);
                    if (format == BGAddonSettings.FormatEnum.Json) partitionWrapper.Repo.Addons.Add(new BGAddonSettings() { Format = BGAddonSettings.FormatEnum.Json });
                    partitionContexts[i] = partitionWrapper;
                }
            }

            //vertical partitioning
            var verticalProvider = partitionAddon.EnabledVertical && !context.verticalDisabled ? new BGPartitionSaveVerticalProvider(originalRepo, partitionAddon) : null;

            //process
            originalRepo.ForEachMeta(meta =>
            {
                var mainMeta = verticalProvider?.GetMeta(meta.Id) ?? mainRepo.GetMeta(meta.Id);

                var metaModel = provider.Get(meta);

                if (metaModel == null || partitions==null) CopyRows(meta, mainMeta);
                else 
                    //partitioned
                    meta.ForEachEntity(entity =>
                    {
                        var index = metaModel.GetPartitionIndex(entity);
                        if (index == null) CopyRow(entity, mainMeta);
                        else
                        {
                            if (index.Value < 0 || index.Value >= partitionContexts.Length)
                            {
                                Debug.Log("BGDatabase: WARNING- Can not get partition with index " + index.Value + ", referenced by " + entity.FullName + " entity #" + entity.Index);
                                CopyRow(entity, mainMeta);
                            }
                            else
                            {
                                var saveContext = partitionContexts[index.Value];
                                if (saveContext == null) return;
                                saveContext.Process(entity);
                            }
                        }
                    });
            });

            var result = new BGPartitionSaveModel();
            result.Add(basicPath, mainRepo.Save());

            var folder = Path.GetDirectoryName(basicPath);
            var basicPathNoExt = Path.GetFileNameWithoutExtension(basicPath);
            partitions?.ForEach(partition =>
            {
                var saveContext = partitionContexts[partition.Entity.Index];
                if (saveContext == null) return;

                // var filePathNoExt = basicPathNoExt + '_' + BGAddonPartition.PartitionFilePathKey + '_' + BGAddonPartition.ToFilePath(partition.Entity.Id);
                var filePathNoExt = BGAddonPartition.GetPartitionPath(basicPathNoExt, partition.Entity, path => CheckName(partition.Entity, path));
                
                // var filePath = Path.ChangeExtension(filePathNoExt, "bytes");
                var filePath = filePathNoExt;
                if (folder != null) filePath = Path.Combine(folder, filePath);
                result.Add(filePath, saveContext.Repo.Save());
            });

            verticalProvider?.ForEachRepo((partition, repo) =>
            {
                // var filePath = basicPathNoExt + '_' + BGAddonPartition.PartitionVerticalFilePathKey + '_' + BGAddonPartition.ToFilePath(partition.Id);
                var filePath =  BGAddonPartition.GetPartitionPath(basicPathNoExt, partition, path => CheckName(partition, path));
                
                if (folder != null) filePath = Path.Combine(folder, filePath);
                result.Add(filePath, repo.Save());
            });

            return result;
        }

        private void CheckName(BGEntity entity, string path)
        {
            foreach (var aChar in path)
            {
                if (!char.IsLetter(aChar) && !char.IsDigit(aChar) && aChar != '_')
                {
                    throw new Exception($"Can not save partition {entity.Name}: field {BGAddonPartition.FileNameField} has invalid value={path}. " 
                                        + $"This field can contain letters, digits and _ symbols only");
                }
            }
        }


        //copy rows from source meta to target meta
        public static void CopyRows(BGMetaEntity from, BGMetaEntity to)
        {
            from.ForEachEntity(entity => CopyRow(entity, to));
        }

        //copy a row from source meta to target meta
        public static void CopyRow(BGEntity entity, BGMetaEntity to)
        {
            var cloneEntity = to.NewEntity(entity.Id);
            entity.Meta.ForEachField(field =>
            {
                if (field.EmptyContent) return;
                var targetField = to.GetField(field.Index);
                targetField.CopyValue(field, entity.Id, entity.Index, cloneEntity.Id);
            });
        }

        //helper class to hold partition model
        private class BGPartitionWrapper
        {
            private readonly BGRepo repo = new BGRepo();

            private BGMetaEntity cachedMeta;

            public BGRepo Repo => repo;

            private readonly BGPartitionModelDefault partition;

            public BGPartitionWrapper(BGPartitionModelDefault partition)
            {
                this.partition = partition;
            }

            public void Process(BGEntity entity)
            {
                if (cachedMeta == null || cachedMeta.Id != entity.MetaId) cachedMeta = entity.Meta.CloneTo(repo, null, null, false);

                CopyRow(entity, cachedMeta);
            }
        }
    }
}