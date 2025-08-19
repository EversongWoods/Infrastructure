/*
<copyright file="BGAddonPartition.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Partitioning addon. With this addon enabled, database can be split up to several chunks (files)
    /// See  <a href="http://www.Origine.com/BGDatabase/Addons/Partition/">this link</a> for more details.
    /// </summary>
    [AddonDescriptor(Name = "Partition", ManagerType = "Origine.BGDatabase.Editor.BGAddonManagerPartition")]
    public class BGAddonPartition : BGAddon
    {
        //================================================================================================
        //                                              static
        //================================================================================================

        public const string PartitionMetaName = "DbPartition";
        public const string PartitionFieldName = "dbPartition";
        public const string PartitionFilePathKey = "p";

        private static List<OnLoadHandler> loadHandlers;

        // The list of partition listeners implementations
        private static List<OnLoadHandler> LoadHandlers
        {
            get
            {
                if (loadHandlers != null) return loadHandlers;
                loadHandlers = new List<OnLoadHandler>();
                var allImplementations = BGUtil.GetAllImplementations(typeof(OnLoadHandler));
                if (allImplementations != null && allImplementations.Count > 0)
                    foreach (var implementation in allImplementations)
                        loadHandlers.Add((OnLoadHandler)Activator.CreateInstance(implementation));

                return loadHandlers;
            }
        }

        //================================================================================================
        //                                              fields
        //================================================================================================

        //loaded partitions
        private readonly HashSet<BGId> loaded = new HashSet<BGId>();

        private bool disableTemporarily;

        /// <summary>
        /// Disable addon temporarily 
        /// </summary>
        public bool DisableTemporarily
        {
            get => disableTemporarily;
            set
            {
                if (disableTemporarily == value) return;
                disableTemporarily = value;
                FireChange();
            }
        }


        /// <summary>
        /// Get partitions table (DbPartition)
        /// </summary>
        public BGMetaEntity PartitionMeta => Repo.GetMeta(PartitionMetaName);

        //  Get partitions table (DbPartition) and checks it for null or emptiness
        private BGMetaEntity PartitionMetaWithCheck
        {
            get
            {
                var meta = PartitionMeta;

                if (meta == null) throw new BGException("Can not find $ meta!", PartitionMetaName);
                if (meta.CountEntities == 0) throw new BGException("$ meta does not have any entity!", PartitionMetaName);

                // if (partitionIndex < 0 || partitionIndex >= meta.CountEntities)
                //     throw new BGException("Can not load a partition with index < 0! Valid index value range is  $-$", 0, meta.CountEntities - 1);
                return meta;
            }
        }

        /// <inheritdoc />
        public override int OnMainDatabaseLoadOrder => 16;

        //================================================================================================
        //                                              enable/disable callbacks
        //================================================================================================
        /// <inheritdoc />
        public override void OnBeforeAdd(BGRepo repo)
        {
            base.OnBeforeAdd(repo);

            if (repo.HasMeta(PartitionMetaName))
                throw new BGException("Can not activate addon: meta with name $ already exists! Please, rename this meta before enabling partition addon", PartitionMetaName);

            CreatePartitionMeta(repo);
        }

        /// <inheritdoc />
        public override void OnDelete(BGRepo repo)
        {
            var meta = repo.GetMeta(PartitionMetaName);
            meta?.Delete();
            loaded.Clear();
        }

        //================================================================================================
        //                                              Configuration
        //================================================================================================
        /// <inheritdoc />
        public override BGAddon CloneTo(BGRepo repo)
        {
            return new BGAddonPartition { Repo = repo, disableTemporarily = disableTemporarily };
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(4);

            //version
            writer.AddInt(1);

            writer.AddBool(disableTemporarily);

            return writer.ToArray();
        }

        /// <inheritdoc />
        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                {
                    disableTemporarily = reader.ReadBool();
                    break;
                }
                default:
                {
                    throw new BGException("Unknown version: $", version);
                }
            }
        }

        /// <inheritdoc />
        public override string ConfigToString()
        {
            var configToString = JsonUtility.ToJson(new Settings
            {
                DisableTemporarily = disableTemporarily
            });
            return configToString;
        }

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            var fromJson = JsonUtility.FromJson<Settings>(config);
            DisableTemporarily = fromJson.DisableTemporarily;
        }

        [Serializable]
        private class Settings
        {
            public bool DisableTemporarily;
        }

        //================================================================================================
        //                                              callbacks
        //================================================================================================
        /// <inheritdoc />
        public override void OnMainDatabaseLoad()
        {
            if (Application.isPlaying) return;

            if (Application.isEditor) LoadAll();
        }

        //================================================================================================
        //                                              methods
        //================================================================================================
        /// <summary>
        /// Is partitioning enabled and has at least 1 partition
        /// </summary>
        public bool Enabled
        {
            get
            {
                if (disableTemporarily) return false;
                var meta = PartitionMeta;
                if (meta == null) return false;
                if (meta.CountEntities == 0) return false;
                return true;
            }
        }

        /// <summary>
        /// Return partitioning model, which can be used to write data to files 
        /// </summary>
        public BGPartitionSaveModel Save(string basicPath)
        {
            return new BGPartitionSaveProcessor().Save(new BGPartitionSaveContext(basicPath, Repo, this, new BGPartitionsModel(Repo), new BGMetaPartitionModelProvider()));
        }

        /// <summary>
        /// Load all partitions
        /// </summary>
        public void LoadAll()
        {
            if (disableTemporarily) return;
            var meta = Repo.GetMeta(PartitionMetaName);
            if (meta == null) return;
            if (meta.CountEntities == 0) return;

            //load all partitions
            // var partitionMeta = Repo.GetMeta(BGAddonPartition.PartitionMetaName);
            meta.ForEachEntity(entity => LoadNoEvent(entity, null));
        }


        /// <summary>
        /// Loads the partition with specified name 
        /// </summary>
        public void Load(string partitionName, BGPartitionLoadRequest request = null)
        {
            var meta = PartitionMetaWithCheck;
            var entity = meta.GetEntity(partitionName);
            if (entity == null) throw new BGException("Can not get a partition with name $", partitionName);
            Load(entity.Index, request);
        }

        /// <summary>
        /// Loads the partition with specified ID 
        /// </summary>
        public void Load(BGId partitionId, BGPartitionLoadRequest request = null)
        {
            var meta = PartitionMetaWithCheck;
            var entity = meta.GetEntity(partitionId);
            if (entity == null) throw new BGException("Can not get a partition with Id $", partitionId);
            Load(entity.Index, request);
        }

        /// <summary>
        /// Loads the partition with specified index 
        /// </summary>
        public void Load(int partitionIndex, BGPartitionLoadRequest request = null)
        {
            if (disableTemporarily) return;
            if (!Application.isPlaying && !BGUtil.TestIsRunning)
            {
                Debug.Log("Trying to load partition while application is not playing. Operation is cancelled.");
                return;
            }

            var partitionEntity = GetPartitionEntity(partitionIndex);
            LoadNoEvent(partitionEntity, request);
            OnAfterLoad(partitionEntity);
        }

        //calls callbacks on partition load
        private static void OnAfterLoad(BGEntity partitionEntity)
        {
            foreach (var handler in LoadHandlers) handler.OnLoad(partitionEntity);
        }

        // load specified partition without firing events
        private void LoadNoEvent(BGEntity partitionEntity, BGPartitionLoadRequest request)
        {
            var loader = Repo.RepoLoader ?? BGRepo.DefaultRepoLoader;
            byte[] content = null;
            BGLoaderForRepo.LoadRequest loadRequest = null;
            if (loader != null)
            {
                loadRequest = new BGLoaderForRepo.LoadRequest(Repo.RepoAssetPath ?? BGRepo.DefaultRepoAssetPath, GetPartitionPaths(partitionEntity.Id));
                content = loader.Load(loadRequest);
            }

            if (content == null)
            {
                var details = loadRequest == null ? "Partition ID is " + partitionEntity.Id : "File path is " + loadRequest.ToPath(loader);
                throw new BGException("Can not load partition file for $ partition! $", partitionEntity.Name, details);
            }

            var repo = new BGRepo(content);

            loaded.Add(partitionEntity.Id);

            if (request != null && request.fireEvents) Merge(repo, Repo);
            else
            {
                Repo.Events.WithEventsDisabled(() => Merge(repo, Repo));
                Repo.Events.FireAnyChange();
            }
        }

        /// <summary>
        /// Unload the partition with specified name
        /// </summary>
        public void Unload(string partitionName, BGPartitionUnLoadRequest request = null)
        {
            var meta = PartitionMetaWithCheck;
            var entity = meta.GetEntity(partitionName);
            if (entity == null) throw new BGException("Can not get a partition with name $", partitionName);
            Unload(entity.Index, request);
        }

        /// <summary>
        /// Unload the partition with specified ID
        /// </summary>
        public void Unload(BGId partitionId, BGPartitionUnLoadRequest request = null)
        {
            var meta = PartitionMetaWithCheck;
            var entity = meta.GetEntity(partitionId);
            if (entity == null) throw new BGException("Can not get a partition with Id $", partitionId);
            Unload(entity.Index, request);
        }

        /// <summary>
        /// Unload the partition with specified index
        /// </summary>
        public void Unload(int partitionIndex, BGPartitionUnLoadRequest request = null)
        {
            if (disableTemporarily) return;
            if (!Application.isPlaying && !BGUtil.TestIsRunning)
            {
                Debug.Log("Trying to unload partition while application is not playing. Operation is cancelled.");
                return;
            }


            var partitionEntity = GetPartitionEntity(partitionIndex);

            if (request != null && request.fireEvents) Unload(partitionEntity);
            else
            {
                Repo.Events.WithEventsDisabled(() => Unload(partitionEntity));
                Repo.Events.FireAnyChange();
            }
        }

        //unload specified partition
        private void Unload(BGEntity partitionEntity)
        {
            var toDelete = new List<BGEntity>();
            var provider = new BGMetaPartitionModelProvider();
            provider.ForEachRootModel(Repo, model =>
            {
                var meta = model.Meta;
                toDelete.Clear();
                meta.ForEachEntity(entity =>
                {
                    var pIndex = model.GetPartitionIndex(entity);
                    if (pIndex == null) return;
                    if (pIndex.Value != partitionEntity.Index) return;
                    toDelete.Add(entity);
                });
                meta.DeleteEntities(toDelete);
                toDelete.Clear();
            });
            foreach (var handler in LoadHandlers) handler.OnUnload(partitionEntity);

            loaded.Remove(partitionEntity.Id);
        }

        //get  partition with specified index
        private BGEntity GetPartitionEntity(int partitionIndex)
        {
            var meta = PartitionMetaWithCheck;

            if (partitionIndex < 0 || partitionIndex >= meta.CountEntities)
                throw new BGException("Can not get partition entity with index $. Valid range is $ - $", partitionIndex, 0, meta.CountEntities - 1);

            var partitionEntity = meta.GetEntity(partitionIndex);
            return partitionEntity;
        }

        //get partition file path for specified partition ID
        public static string[] GetPartitionPaths(BGId id)
        {
            return new string[] { PartitionFilePathKey, ToFilePath(id) };
        }

        //================================================================================================
        //                                              Nested
        //================================================================================================
        /// <summary>
        /// Partitions loading/unloading listeners
        /// </summary>
        public interface OnLoadHandler
        {
            /// <summary>
            /// Called on loading specified partition
            /// </summary>
            void OnLoad(BGEntity partitionEntity);
            /// <summary>
            /// Called on unloading specified partition
            /// </summary>
            void OnUnload(BGEntity partitionEntity);
            /// <summary>
            /// can be used to modify merge settings
            /// </summary>
            void UpdateMergeSettings(BGMergeSettingsEntity settings);
        }

        //================================================================================================
        //                                              Static
        //================================================================================================
        /// <summary>
        /// Get partition table (DbPartition) for specified repo 
        /// </summary>
        public static BGMetaEntity GetPartitionMeta(BGRepo repo)
        {
            return repo.GetMeta(PartitionMetaName);
        }

        /// <summary>
        /// Create partition table (DbPartition) for specified repo 
        /// </summary>
        public static void CreatePartitionMeta(BGRepo repo)
        {
            new BGMetaRow(repo, PartitionMetaName).Addon = "Partition";
        }

        /// <summary>
        /// Is specified table support partitioning 
        /// </summary>
        public static bool SupportPartitioningField(BGMetaEntity meta)
        {
            if (string.Equals(meta.Name, PartitionMetaName)) return false;
            if (!meta.SupportPartitioningField) return false;
            if (!BGLocalizationUglyHacks.SupportPartitioning(meta)) return false;
            return true;
        }

        /// <summary>
        /// Merges source repo to target repo
        /// </summary>
        private static void Merge(BGRepo source, BGRepo target)
        {
            var settings = new BGMergeSettingsEntity()
            {
                //we do not need to update existing or remove orphaned
                AddMissing = true
            };
            foreach (var handler in LoadHandlers) handler.UpdateMergeSettings(settings);
            Merge(source, target, settings);
        }
        
        /// <summary>
        /// Merges source repo to target repo using provided merge settings
        /// </summary>
        public static void Merge(BGRepo source, BGRepo target, BGMergeSettingsEntity settings)
        {
            if (settings == null) throw new Exception("Settings can not be null!");
            new BGMergerEntity(null, source, target, settings).Merge();
        }

        /// <summary>
        /// Is partition with ID=entityId is loaded
        /// </summary>
        public bool IsLoaded(BGId entityId)
        {
            return loaded.Contains(entityId);
        }

        /// <summary>
        /// Iterate all loaded partitions
        /// </summary>
        public void ForEachLoaded(Action<BGEntity> action)
        {
            var meta = PartitionMeta;
            if (meta == null) return;
            foreach (var id in loaded)
            {
                var entity = meta.GetEntity(id);
                if (entity == null) continue;
                action(entity);
            }
        }

        /// <summary>
        /// Convert ID to safe file path representation
        /// </summary>
        public static string ToFilePath(BGId id)
        {
            return id.ToString().Replace('/', '!');
        }

        /// <summary>
        /// Is partitioning enabled for provided repo
        /// </summary>
        public static bool IsEnabled(BGRepo repo = null)
        {
            if (repo == null) repo = BGRepo.I;
            var addon = repo.Addons.Get<BGAddonPartition>();
            return addon != null && addon.Enabled;
        }

        /// <summary>
        /// load partition request
        /// </summary>
        public class BGPartitionLoadRequest
        {
            public bool fireEvents;
        }

        /// <summary>
        /// unload partition request
        /// </summary>
        public class BGPartitionUnLoadRequest
        {
            public bool fireEvents;
        }

        //================================================================================================
        //                                              Nested
        //================================================================================================
    }
}