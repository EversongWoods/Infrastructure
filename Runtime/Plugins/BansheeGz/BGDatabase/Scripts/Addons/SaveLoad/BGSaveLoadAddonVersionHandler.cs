/*
<copyright file="BGSaveLoadAddonVersionHandler.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public static class BGSaveLoadAddonVersionHandler
    {
        public const string MetaName = "SYS_PROPERTY";
        public const string ValueFieldName = "value";
        public const string VersionEntityName = "dbVersion";
        public const string VersionFieldName = "dbVersion";

        public static BGMergeSettingsEntity GetSetting(BGRepo repo, BGMergeSettingsEntity settings)
        {
            //check setup
            var versionProvider = new VersionProvider(repo);
            if (!versionProvider.Valid) return settings;
            
            if(!versionProvider.AreSettingsOk(settings)) return settings;

            //at this point we know the setup is ok. try to find affected tables if any
            var metaId2Provider = GetProviders(repo, settings);
            // we still need a controller to prevent SYS_PROPERTY.dbVersion value from changing
            // if (metaId2Provider.Count == 0) return settings;

            //clone the settings
            var settingsClone = (BGMergeSettingsEntity)settings.Clone();
            var existingController = settings.NewController(null);
            var newController = new RowController(metaId2Provider);
            settingsClone.Controller = existingController == null ? (object)newController : new RowControllerDelegate(newController, existingController);
            return settingsClone;
        }

        public static Dictionary<BGId, EntityVersionProvider> GetProviders(BGRepo repo, BGMergeSettingsEntity settings)
        {
            var metaId2Provider = new Dictionary<BGId, EntityVersionProvider>();
            var metaCount = repo.CountMeta;
            for (var i = 0; i < metaCount; i++)
            {
                var meta = repo.GetMeta(i);
                if (!settings.IsRemovingOrphaned(meta.Id)) continue;
                var field = meta.GetField(VersionFieldName, false) as BGFieldIntContract;
                if (field != null) metaId2Provider[meta.Id] = new EntityVersionProviderRow(field);
                else if (meta is BGMetaNestedContract nestedMeta)
                {
                    var currentNestedMeta = nestedMeta;
                    var path = new List<BGFieldRelationSingleContract>();
                    while (currentNestedMeta != null)
                    {
                        path.Add(currentNestedMeta.OwnerRelation);
                        var parentTable = currentNestedMeta.Owner;
                        var versionField = parentTable.GetField(VersionFieldName, false) as BGFieldIntContract;
                        if (versionField != null)
                        {
                            metaId2Provider[meta.Id] = new EntityVersionProviderNested(path, versionField);
                            currentNestedMeta = null;
                        }
                        else if (parentTable is BGMetaNestedContract parentNested) currentNestedMeta = parentNested;
                        else currentNestedMeta = null;
                    }
                }
            }
            return metaId2Provider;
        }

        public class RowController :
            BGMergeSettingsEntity.IMergeReceiver,
            BGMergeSettingsEntity.IRemoveOrphanedReceiver,
            BGMergeSettingsEntity.IUpdateMatchingReceiver
        {
            private readonly Dictionary<BGId, EntityVersionProvider> metaId2Provider;
            public bool IsLoading;
            private int savedVersion;
            private BGId lastMetaId;
            private EntityVersionProvider lastProvider;
            public RowController(Dictionary<BGId, EntityVersionProvider> metaId2Provider) => this.metaId2Provider = metaId2Provider;

            public virtual bool OnBeforeMerge(BGRepo from, BGRepo to)
            {
                IsLoading = to == BGRepo.I;
                if (IsLoading) savedVersion = new VersionProvider(from).Version;
                return false;
            }

            public virtual void OnAfterMerge(BGRepo from, BGRepo to)
            {
            }

            public virtual bool OnBeforeDelete(BGEntity toEntity)
            {
                if (!IsLoading) return false;
                if (toEntity.MetaId != lastMetaId)
                {
                    lastMetaId = toEntity.MetaId;
                    lastProvider = BGUtil.Get(metaId2Provider, toEntity.MetaId);
                }

                if (lastProvider == null) return false;
                return lastProvider.GetVersion(toEntity) > savedVersion;
            }

            public virtual bool OnBeforeUpdate(BGEntity from, BGEntity to)
            {
                if (!IsLoading) return false;
                if (to.MetaName == MetaName && to.Name == VersionEntityName) return true;
                return false;
            }
        }

        public class RowControllerDelegate :
            BGMergeSettingsEntity.IMergeReceiver,
            BGMergeSettingsEntity.IRemoveOrphanedReceiver,
            BGMergeSettingsEntity.IUpdateMatchingReceiver,
            BGMergeSettingsEntity.IAddMissingReceiver,
            BGMergeSettingsEntity.IUpdateMatchingFieldReceiver,
            BGMergeSettingsEntity.ICopyValueProcessor
        {
            private readonly RowController newController;
            private readonly BGMergeSettingsEntity.IMergeReceiver mergeReceiver;
            private readonly BGMergeSettingsEntity.IRemoveOrphanedReceiver removeOrphanedReceiver;
            private readonly BGMergeSettingsEntity.IUpdateMatchingReceiver updateMatchingReceiver;
            private readonly BGMergeSettingsEntity.IAddMissingReceiver addMissingReceiver;
            private readonly BGMergeSettingsEntity.IUpdateMatchingFieldReceiver updateMatchingFieldReceiver;
            private readonly BGMergeSettingsEntity.ICopyValueProcessor copyValueProcessor;

            public RowControllerDelegate(RowController newController, object existingController)
            {
                this.newController = newController;
                mergeReceiver = existingController as BGMergeSettingsEntity.IMergeReceiver;
                removeOrphanedReceiver = existingController as BGMergeSettingsEntity.IRemoveOrphanedReceiver;
                updateMatchingReceiver = existingController as BGMergeSettingsEntity.IUpdateMatchingReceiver;
                addMissingReceiver = existingController as BGMergeSettingsEntity.IAddMissingReceiver;
                updateMatchingFieldReceiver = existingController as BGMergeSettingsEntity.IUpdateMatchingFieldReceiver;
                copyValueProcessor = existingController as BGMergeSettingsEntity.ICopyValueProcessor;
            }

            public bool OnBeforeMerge(BGRepo from, BGRepo to)
            {
                newController.OnBeforeMerge(from, to);
                if (!newController.IsLoading) return false;
                return mergeReceiver?.OnBeforeMerge(from, to) ?? false;
            }

            public void OnAfterMerge(BGRepo from, BGRepo to)
            {
                if (!newController.IsLoading) return;
                newController.OnAfterMerge(from, to);
                mergeReceiver?.OnAfterMerge(from, to);
            }

            public bool OnBeforeDelete(BGEntity toEntity)
            {
                if (!newController.IsLoading) return false;
                if (newController.OnBeforeDelete(toEntity)) return true;
                return removeOrphanedReceiver?.OnBeforeDelete(toEntity) ?? false;
            }

            public bool OnBeforeUpdate(BGEntity from, BGEntity to)
            {
                if (!newController.IsLoading) return false;
                if (newController.OnBeforeUpdate(from, to)) return true;
                return updateMatchingReceiver?.OnBeforeUpdate(from, to) ?? false;
            }

            public bool OnBeforeAdd(BGEntity fromEntity)
            {
                if (!newController.IsLoading) return false;
                return addMissingReceiver?.OnBeforeAdd(fromEntity) ?? false;
            }

            public bool OnBeforeFieldUpdate(BGField fromField, BGField toField, BGEntity from, BGEntity to)
            {
                if (!newController.IsLoading) return false;
                return updateMatchingFieldReceiver?.OnBeforeFieldUpdate(fromField, toField, from, to) ?? false;
            }


            public bool ShouldBeProcessed(BGMergeSettingsEntity.CopyValueInitContext context)
            {
                if (!newController.IsLoading) return false;
                return copyValueProcessor?.ShouldBeProcessed(context) ?? false;
            }

            public bool Process(BGMergeSettingsEntity.CopyValueContext context)
            {
                if (!newController.IsLoading) return false;
                return copyValueProcessor?.Process(context) ?? false;
            }
        }

        public interface EntityVersionProvider
        {
            int GetVersion(BGEntity entity);
        }

        public class EntityVersionProviderRow : EntityVersionProvider
        {
            private readonly BGFieldIntContract versionField;
            public int GetVersion(BGEntity entity) => versionField[entity.Index];
            public EntityVersionProviderRow(BGFieldIntContract versionField) => this.versionField = versionField;
        }

        public class EntityVersionProviderNested : EntityVersionProvider
        {
            private readonly List<BGFieldRelationSingleContract> path;
            private readonly BGFieldIntContract versionField;

            public int GetVersion(BGEntity entity)
            {
                for (var i = 0; i < path.Count; i++)
                {
                    var relation = path[i];
                    entity = relation[entity.Index];
                    if (entity == null) return 0;
                }

                return versionField[entity.Index];
            }

            public EntityVersionProviderNested(List<BGFieldRelationSingleContract> path, BGFieldIntContract versionField)
            {
                this.path = path;
                this.versionField = versionField;
            }
        }

        public class VersionProvider
        {
            public readonly int Version;
            public readonly BGMetaEntity SysMeta;
            public readonly BGField<string> ValueField;
            public readonly string Error;
            public  bool Valid => Error == null; 
            public VersionProvider(BGRepo repo)
            {
                Error = MetaName + " meta not found";
                SysMeta = repo.GetMeta(MetaName);
                if (SysMeta == null) return;
                Error = MetaName + "." + ValueFieldName + " field not found or not a string field";
                var valueFieldObj = SysMeta.GetField(ValueFieldName, false);
                if (!(valueFieldObj is BGField<string> valueField)) return;
                ValueField = valueField;
                Error = MetaName + "." + VersionEntityName + " entity not found";
                var versionEntity = SysMeta.GetEntity(VersionEntityName);
                if (versionEntity == null) return;

                Error = MetaName + "." + VersionEntityName + " entity does not have a valid int value";
                var valueStr = valueField[versionEntity.Index];
                if (!int.TryParse(valueStr, out Version)) return;
                Error = null;
            }
            public bool AreSettingsOk(BGMergeSettingsEntity settings)
            {
                if (!Valid) return false;
                if (!settings.IsUpdatingMatching(SysMeta.Id)) return false;
                var metaSettings = settings.GetSettings(SysMeta.Id);
                if (metaSettings != null && metaSettings.UseIncludedFields)
                {
                    if(!metaSettings.HasField(ValueField.Id)) return false;
                    if(!metaSettings.HasField(ValueField.Meta.NameField.Id)) return false;
                }
                return true;
            }
        }
    }
}