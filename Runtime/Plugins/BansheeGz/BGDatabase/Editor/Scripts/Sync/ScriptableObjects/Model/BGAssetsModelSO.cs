/*
<copyright file="BGAssetsModelSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGAssetsModelSO
    {
        private readonly Dictionary<BGId, MetaModel> Id2MetaData = new Dictionary<BGId, MetaModel>();
        private readonly BGMergeSettingsEntity settings;
        private readonly BGLogger logger;
        private readonly bool forImport;

        public BGRepoModelSO RepoModel { get; }

        public BGAssetsModelSO(BGLogger logger, BGRepoModelSO repoModel, BGMergeSettingsEntity settings, bool forImport)
        {
            RepoModel = repoModel;
            this.settings = settings;
            this.logger = logger;
            this.forImport = forImport;
            var repo = settings.NewRepo(BGRepo.I, false);
            logger.Section("Reading scriptable objects assets", () => repo.ForEachMeta(meta =>
            {
                var model = repoModel.Get(meta.Id);
                if (model == null) return;
                ReadMetaAssets(meta, model);
            }));
        }

        public void ForEachMeta(Action<MetaModel> action)
        {
            foreach (var pair in Id2MetaData) action(pair.Value);
        }

        public MetaModel Get(BGId metaId) => BGUtil.Get(Id2MetaData, metaId);

        private void ReadMetaAssets(BGMetaEntity meta, BGRepoModelSO.MetaModel model)
        {
            logger.SubSectionStart("Reading assets for $ meta", meta.Name);
            try
            {
                var metaModel = new MetaModel(this, meta, model);
                Id2MetaData.Add(meta.Id, metaModel);

                var metaMetaModel = RepoModel.Get(meta.Id);
                var dataSource = RepoModel.DataSource;
                var folder = Path.Combine(dataSource.RealFolder, meta.Name);
                if (!Directory.Exists(folder))
                {
                    if (forImport) throw new BGException("The folder $ for meta $ does not exist!", folder, meta.Name);
                    logger.AppendWarning("$ meta is skipped, because folder $ does not exist!", meta.Name, folder);
                    return;
                }


                var found = 0;
                var skipped = 0;
                var relativeFolder = BGEditorUtility.GetRelativePath(folder);
                var guids = AssetDatabase.FindAssets("t:" + BGCodeGeneratorSO.BaseClassName, new[] { relativeFolder });
                foreach (var guid in guids)
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                    found++;
                    if (asset.GetType() != metaMetaModel.Type)
                    {
                        skipped++;
                        continue;
                    }

                    BGEntity entity;
                    if (metaMetaModel.TryGetId(asset, out var entityId))
                    {
                        if (meta.HasEntity(entityId))
                        {
                            logger.AppendWarning("Asset with duplicate ID=$ is detected. Asset path=$. Skipping the asset...", entityId.ToString(), path);
                            skipped++;
                            continue;
                        }

                        entity = meta.NewEntity(entityId);
                    }
                    else
                    {
                        entity = meta.NewEntity();
                        metaMetaModel.SetId(asset, entity.Id);
                        EditorUtility.SetDirty(asset);
                        // very slow and unnecessary
                        // AssetDatabase.SaveAssetIfDirty(asset);   
                    }

                    var entityModel = metaModel.Add(entity, asset, false);
                    foreach (var fieldModel in metaModel.Fields) fieldModel.Model.Copy(entityModel.Asset, fieldModel.Field, entityModel.Entity.Index);
                }

                logger.AppendLine("$ scriptable object assets found, $ valid,  $ skipped", found, found - skipped, skipped);
            }
            finally
            {
                logger.SubSectionEnd();
            }
        }

        public class MetaModel
        {
            private readonly Dictionary<BGId, EntityModel> Id2Entity = new Dictionary<BGId, EntityModel>();

            public BGAssetsModelSO RepoModel { get; }

            public BGMetaEntity Meta { get; }
            public BGRepoModelSO.MetaModel Model { get; }
            public List<FieldModel> Fields { get; }

            public MetaModel(BGAssetsModelSO repoModel, BGMetaEntity meta, BGRepoModelSO.MetaModel model)
            {
                RepoModel = repoModel;
                Meta = meta;
                Model = model;
                Fields = new List<FieldModel>();
                model.ForEachField(fieldModel => Fields.Add(new FieldModel(meta.GetField(fieldModel.Field.Id), fieldModel)));
            }

            public void ForEachEntity(Action<EntityModel> action)
            {
                foreach (var pair in Id2Entity) action(pair.Value);
            }

            public EntityModel GetEntity(BGId entityId) => BGUtil.Get(Id2Entity, entityId);

            public EntityModel Add(BGEntity entity, ScriptableObject scriptableObject, bool isNew)
            {
                var model = new EntityModel(this, entity, scriptableObject, isNew);
                Id2Entity[entity.Id] = model;
                return model;
            }

            public void Remove(BGId entityId) => Id2Entity.Remove(entityId);
        }

        public class FieldModel
        {
            public BGField Field { get; }
            public BGRepoModelSO.FieldModel Model { get; }

            public FieldModel(BGField field, BGRepoModelSO.FieldModel model)
            {
                Field = field;
                Model = model;
            }
        }

        public class EntityModel
        {
            //this is the entity, which was read from SO asset, not the actual entity from BGRepo.I
            public BGEntity Entity { get; }
            public MetaModel MetaModel { get; }
            public ScriptableObject Asset { get; }
            public bool IsNew { get; }

            public EntityModel(MetaModel metaModel, BGEntity entity, ScriptableObject asset, bool isNew)
            {
                MetaModel = metaModel;
                Entity = entity;
                Asset = asset;
                IsNew = isNew;
            }
        }
    }
}