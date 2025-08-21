/*
<copyright file="BGExportSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGExportSO
    {
        public void Export(BGLogger logger, BGDsSO dataSource, BGMergeSettingsEntity settings)
        {
            var error = dataSource.Error;
            if (error != null) throw new Exception(error);

            var assetsModel = new BGAssetsModelSO(logger,
                new BGRepoModelSO(logger, dataSource, settings.IsMetaIncluded, settings.IsFieldIncluded, true),
                settings, false
            );

            //we need to build mode early to process exception before processing data
            var id2ReverseRelationModel = new Dictionary<BGId, BGReverseRelationsSO.MetaModel>();
            assetsModel.ForEachMeta(model =>
            {
                var reverseRelationsModel = BGReverseRelationsSO.GetReverseRelationModel(model, settings.IsMetaIncluded, settings.IsFieldIncluded);
                if (reverseRelationsModel == null) return;
                id2ReverseRelationModel[model.Meta.Id] = reverseRelationsModel;
            });

            //assets
            var basePath = Path.Combine("Assets", dataSource.Folder);
            logger.Section("Processing new and orphaned assets", () =>
            {
                assetsModel.ForEachMeta(model =>
                {
                    var meta = BGRepo.I.GetMeta(model.Meta.Id);

                    var metaFolder = Path.Combine(basePath, meta.Name);
                    if (!AssetDatabase.IsValidFolder(metaFolder))
                    {
                        logger.AppendLine("Creating $ folder", metaFolder);
                        AssetDatabase.CreateFolder(basePath, meta.Name);
                        // Directory.CreateDirectory(folder);
                        AssetDatabase.ImportAsset(BGEditorUtility.GetRelativePath(metaFolder));
                    }


                    //added
                    if (settings.IsAddingMissing(meta.Id))
                    {
                        logger.SubSection(() =>
                        {
                            var nameHandler = BGSOAssetNameHandler.GetNameHandler(dataSource, meta);
                            var created = 0;
                            meta.ForEachEntity(entity =>
                            {
                                var entityModel = model.GetEntity(entity.Id);
                                if (entityModel != null) return;

                                created++;
                                entityModel = model.Add(model.Meta.NewEntity(entity.Id), ScriptableObject.CreateInstance(model.Model.Type), true);
                                var name = nameHandler.GetName(metaFolder, entity, true, dataSource.MaxFileNameLength);
                                //we need to set ID immediately
                                entityModel.MetaModel.Model.SetId(entityModel.Asset, entity.Id);

                                var assetPath = Path.ChangeExtension(Path.Combine(metaFolder, name), "asset");
                                AssetDatabase.CreateAsset(entityModel.Asset, assetPath);
                                //seems unnecessary
                                // AssetDatabase.ImportAsset(assetPath);  
                            });
                            if (created > 0) logger.SetCurrentSubSectionMessage("Creating $ new assets for $ meta", created, meta.Name);
                            else logger.SetCurrentSubSectionMessage("No need to create new assets for $ meta", meta.Name);
                        }, "");
                    }


                    //deleted
                    if (settings.IsRemovingOrphaned(meta.Id))
                    {
                        var deleted = new List<BGAssetsModelSO.EntityModel>();
                        model.ForEachEntity(entityModel =>
                        {
                            if (meta.GetEntity(entityModel.Entity.Id) == null) deleted.Add(entityModel);
                        });
                        if (deleted.Count > 0)
                        {
                            logger.SubSection(() =>
                            {
                                foreach (var entityModel in deleted)
                                {
                                    model.Remove(entityModel.Entity.Id);
                                    if (entityModel.Asset != null)
                                    {
                                        var path = AssetDatabase.GetAssetPath(entityModel.Asset);
                                        if (!string.IsNullOrEmpty(path)) AssetDatabase.DeleteAsset(path);
                                    }
                                }

                                logger.SetCurrentSubSectionMessage("Deleting $ orphaned assets for $ meta", deleted.Count, meta.Name);
                            }, "");
                        }
                    }
                });
            });


            //fields
            logger.Section("Copying fields data from database to assets", () =>
            {
                assetsModel.ForEachMeta(model =>
                {
                    var meta = BGRepo.I.GetMeta(model.Meta.Id);
                    var fields = new List<Tuple<BGField, BGAssetsModelSO.FieldModel>>();
                    foreach (var fieldModel in model.Fields) fields.Add(Tuple.Create(meta.GetField(fieldModel.Field.Id), fieldModel));

                    id2ReverseRelationModel.TryGetValue(model.Meta.Id, out var reverseRelationsModel);
                    model.ForEachEntity(entityModel =>
                    {
                        //entityModel.Entity is the entity, read from SO asset, entity is the actual entity from database
                        var entity = meta.GetEntity(entityModel.Entity.Id);
                        if (entity == null) return;
                        foreach (var (field, fieldModel) in fields) fieldModel.Model.Copy(field, entity.Index, entityModel.Asset, assetsModel);

                        reverseRelationsModel?.Export(entityModel);

                        EditorUtility.SetDirty(entityModel.Asset);
                        // very slow and unnecessary 
                        // AssetDatabase.SaveAssetIfDirty(entityModel.Asset);
                    });
                });
            });

            //rename
            if (dataSource.RenameAssetsOnExport)
        {
                logger.Section("Renaming assets", () =>
            {
                    assetsModel.ForEachMeta(model =>
                    {
                        var meta = BGRepo.I.GetMeta(model.Meta.Id);
                        var metaFolder = Path.Combine(basePath, meta.Name);
                        var nameHandler = BGSOAssetNameHandler.GetNameHandler(dataSource, meta);
                        int renamed = 0, skipped = 0;
                        model.ForEachEntity(entityModel =>
                        {
                            if (entityModel.IsNew) return;
                            //entityModel.Entity is the entity, read from SO asset, we need actual entity from database
                            var entity = meta.GetEntity(entityModel.Entity.Id);
                            if (entity == null) return; //is it possible?
                            var existingPath = AssetDatabase.GetAssetPath(entityModel.Asset);
                            var existingBaseName = Path.ChangeExtension(Path.GetFileName(existingPath), null);
                            var targetBaseName = nameHandler.GetName(metaFolder, entity, false, dataSource.MaxFileNameLength);
                            if (existingBaseName == targetBaseName) return;
                            var targetPath = Path.ChangeExtension(Path.Combine(metaFolder, targetBaseName), "asset");
                            if (AssetExists(targetPath))
                            {
                                logger.AppendWarning("Can not rename $ asset from $ to $ because the path is already in use", entityModel.Asset.name, existingPath, targetPath);
                                skipped++;
            }
                            else
                            {
                                var newNameWithExt = Path.ChangeExtension(targetBaseName, "asset");
                                var renamingError = AssetDatabase.RenameAsset(existingPath, newNameWithExt);
                                if (string.IsNullOrEmpty(renamingError)) renamed++;
                                else
            {
                                    logger.AppendWarning("Can not rename $ asset to $, the error is $", existingPath, newNameWithExt, renamingError);
                                    skipped++;
                                }
                            }
                        });
                        logger.AppendLine("Renamed $ assets for $ meta, $ skipped", renamed, meta.Name, skipped);
                    });
                });
            }
        }

        internal static bool AssetExists(string path) => !string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets));
    }
}