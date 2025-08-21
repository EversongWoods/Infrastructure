/*
<copyright file="BGAddonManagerLocalization.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGAddonManagerLocalization : BGAddonManagerA
    {
        public override BGView GetView()
        {
            return new BGPaneLocalization();
        }

        public override void Save(BGRepoSavingContext context)
        {
            //partitions
            var partitionAddon = BGRepo.I.Addons.Get<BGAddonPartition>();
            var partitionsModel = partitionAddon != null && partitionAddon.EnabledHorizontal ? new BGPartitionsModel(BGRepo.I) : null;

            // save locale data
            var localization = BGRepo.I.Addons.Get<BGAddonLocalization>();
            // List<string> localeAssetsPathes = null;
            if (localization != null)
            {
                var locales = localization.Locales;
                var loader = BGRepo.DefaultRepoLoader;

                //load all locales for custom loader at runtime
                CheckCustomLocalizationRuntimeAllLoaded(loader, localization.Structure, locales);

                var locale2Repo = BGLocalizationSaveManager.Save();
                // localeAssetsPathes = new List<string>();
                foreach (var pair in locale2Repo)
                {
                    var locale = pair.Key;
                    var repo = pair.Value;

                    if (!locales.Any(entity => string.Equals(entity.Name, locale))) return;

                    var localizationFilePath = new BGLoaderForRepo.LoadRequest(BGRepo.I.RepoAssetPath ?? BGRepo.DefaultRepoAssetPath, BGAddonLocalization.GetLocalePaths(locale)).ToPath(loader);
                    // var localizationFilePath = localization.GetLocalizationFilePath(locale);
                    string localeAssetPath = null;
                    switch (loader)
                    {
                        case BGLoaderForRepoResources _:
                        {
                            /*
                        var localeAsset = Resources.Load<TextAsset>(localizationFilePath);
                        if (localeAsset != null)
                        {
                            localeAssetPath = AssetDatabase.GetAssetPath(localeAsset);
                            localeAssetsPathes.Add(localeAssetPath);
                        }
                        else
                        {
                        }
*/
                            var databasePath = AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId);
                            localeAssetPath = Path.Combine(new FileInfo(databasePath).Directory.FullName, localizationFilePath);
                            localeAssetPath = Path.ChangeExtension(localeAssetPath, ".bytes");
                            break;
                        }
                        case BGLoaderForRepoStreamingAssets _:
                        {
                            var streamingAssetFolder = Path.Combine("Assets", BGLoaderForRepoStreamingAssets.FolderName);
                            var path = Path.Combine(streamingAssetFolder, localizationFilePath);
                            var localeAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                            localeAssetPath = localeAsset != null ? AssetDatabase.GetAssetPath(localeAsset) : Path.Combine(Application.streamingAssetsPath, localizationFilePath);
                            break;
                        }
                        case BGLoaderForRepoCustom _:
                        {
                            var databasePath = BGRepo.DefaultRepoAssetId != 0 ? AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId) : BGRepoCustomLocation.CustomDatabasePath;
                            if (string.IsNullOrEmpty(databasePath)) throw new Exception("Can not save data for " + locale + " locale: can not find main database file path!");
                            localeAssetPath = Path.Combine(new FileInfo(databasePath).Directory.FullName, localizationFilePath);
                            localeAssetPath = Path.ChangeExtension(localeAssetPath, ".bytes");
                            break;
                        }
                    }

                    if (string.IsNullOrEmpty(localeAssetPath)) throw new BGException("Can not save data for locale $ - asset path is null!", locale);

                    if (partitionsModel == null)
                        //no partitions
                        // File.WriteAllBytes(localeAssetPath, result);
                        context.Add(new BGRepoSavingContext.SavingResource(localeAssetPath, new BGRepoBinary().Write(repo), true));
                    else Save(repo, localeAssetPath, partitionAddon, context, partitionsModel);

                    //                    if (localeAsset != null) EditorUtility.SetDirty(localeAsset);
                }
            }

            //purge the cache
            if(!EditorApplication.isPlaying && !context.FileExport) context.AddPostProcessAction(BGLocalizationReposCache.Unload);

//            AssetDatabase.SaveAssets();
            // if (localeAssetsPathes != null) localeAssetsPathes.ForEach(AssetDatabase.ImportAsset);
        }

        private static void CheckCustomLocalizationRuntimeAllLoaded(BGLoaderForRepo loader, BGLocalizationStructure structure, List<BGEntity> locales)
        {
            if (!EditorApplication.isPlaying) return;
            if (!(loader is BGLoaderForRepoCustom)) return;
            if (BGUtil.IsEmpty(locales)) return;
            var databasePath = BGRepo.DefaultRepoAssetId != 0 ? AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId) : BGRepoCustomLocation.CustomDatabasePath;
            if (string.IsNullOrEmpty(databasePath)) throw new Exception("Can not save data : can not find main database file path!");

            foreach (var locale in locales)
            {
                if (BGLocalizationReposCache.IsLoaded(locale.Name)) continue;

                if (BGRepo.DefaultRepoCustomLoaderModel == null) throw new Exception("Can not save- BGRepo.DefaultRepoCustomLoaderModel == null ");
                var localizationFilePath = new BGLoaderForRepo.LoadRequest(BGRepo.I.RepoAssetPath ?? BGRepo.DefaultRepoAssetPath, BGAddonLocalization.GetLocalePaths(locale.Name)).ToPath(loader);
                var localeAssetPath = Path.Combine(new FileInfo(databasePath).Directory.FullName, localizationFilePath);
                localeAssetPath = Path.ChangeExtension(localeAssetPath, ".bytes");
                
                if (!File.Exists(localeAssetPath)) throw new Exception("Can not save data : file for localization data does not exist! file path=" + localeAssetPath);
                BGRepo.DefaultRepoCustomLoaderModel.Add(Path.GetFileNameWithoutExtension(localizationFilePath), new BGRepoCustomLoaderModel.DatabaseResource(File.ReadAllBytes(localeAssetPath)));
            }
        }

        private void Save(BGRepo repo, string baseAssetPath, BGAddonPartition partitionAddon, BGRepoSavingContext context, BGPartitionsModel partitionsModel)
        {
            var provider = new BGMetaPartitionModelLocalizationProvider(partitionsModel.Repo);
            var saveModel = new BGPartitionSaveProcessor().Save(new BGPartitionSaveContext(baseAssetPath, repo, partitionAddon, partitionsModel, provider, true));
            saveModel.ForEach((path, result) =>
            {
                var pathWithExt = Path.ChangeExtension(path, "bytes");
                context.Add(new BGRepoSavingContext.SavingResource(pathWithExt, result, true));
            });
        }
    }
}