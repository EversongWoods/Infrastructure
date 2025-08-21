/*
<copyright file="BGMergerLocalization.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGMergerLocalization : BGCustomMergerI
    {
        public void Check(BGCustomMergerProcessContext context) => new BGMergerLocalizationChecker().Check(context);

        public void Process(BGCustomMergerProcessContext context)
        {
            var repo0 = context.repo0;
            var repo1 = context.repo1;
            var repo2 = context.repo2;
            var result = context.result.changes;

            var localization0 = repo0?.Addons.Get<BGAddonLocalization>();
            var localization1 = repo1.Addons.Get<BGAddonLocalization>();
            var localization2 = repo2.Addons.Get<BGAddonLocalization>();
            if (localization1 == null && localization2 == null) return;
            if (localization1 == null || localization2 == null)
            {
                //added or deleted
                new BGMergerLocalizationModelsRemover().RemoveLocalizationData(true, true, result);

                var addonAdded = new BGMergeLocalizationAdded(repo1, repo2, localization2);
                var addonDeleted = new BGMergeLocalizationDeleted(repo1, repo2, localization1);
                if (repo0 == null)
                {
                    if (localization1 == null) result.Insert(0, addonAdded);
                    else result.Insert(0, addonDeleted);
                }
                else
                {
                    if (localization1 == null && localization0 == null) result.Insert(0, addonAdded);
                    else if (localization1 != null && localization0 != null) result.Insert(0, addonDeleted);
                }
            }
            else
            {
                //both exists
                new BGMergerLocalizationModelsRemover().RemoveLocalizationData(false, false, result);

                //locale added/removed
                new BGMergerLocalizationAddRemoveLocales().LocaleAddedRemoved(context, localization0, localization1, localization2);

                //changes in locales
                new BGMergerLocalizationLocaleMetaChanges().LocaleDataChanges(context, localization0, localization1, localization2);

                //locale added/removed
                new BGMergerLocalizationModelsReplacer().ReplaceLocalizationMeta(context);
                
            }
        }


 

        public void OnSave(string path, BGRepo repo)
        {
            var localization = repo.Addons.Get<BGAddonLocalization>();
            if (localization == null) return;
            if (!File.Exists(path)) return;

            var toImport = BGEditorUtility.PathUnderProject(path) ? new List<string>() : null;

            var locale2Repo = BGLocalizationSaveManager.Save(repo);
            foreach (var pair in locale2Repo)
            {
                var locale = pair.Key;
                var localeRepo = pair.Value;

                var localeRepoPath = Path.ChangeExtension(Path.ChangeExtension(path, null) + "_locale_" + locale, "bytes");
                // localization.SyncEntities(locale, localeRepo);
                var result = new BGRepoBinary().Write(localeRepo);
                File.WriteAllBytes(localeRepoPath, result);

                toImport?.Add(BGEditorUtility.GetRelativePath(localeRepoPath));
            }

            if (toImport != null)
                foreach (var localePath in toImport)
                    AssetDatabase.ImportAsset(localePath);
        }

        public void OnLoad(BGRepo repo)
        {
            var localization = repo.Addons.Get<BGAddonLocalization>();
            if (localization == null) return;
            if (!(repo.RepoLoader is BGLoaderForRepoFile repoLoader)) return;

            var structure = new BGLocalizationStructure(repo);
            foreach (var locale in structure.Locales)
                BGLocalizationReposCache.Load(structure, new BGLocalizationLoadingContext(locale.Name)
                {
                    BasePath = repoLoader.FilePath,
                    NotMain = true,
                    PushFieldsConfig = new BGLocalizationLoadingContext.PushFieldValuesConfig()
                    {
                        LoadPartitionsMode = BGLocalizationLoadingContext.LoadPartitionsModeEnum.LoadAll
                    }
                });
        }
    }
}