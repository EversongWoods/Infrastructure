/*
<copyright file="BGCustomMergerLocalization.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCustomMergerLocalization : BGMerger.CustomMergerI
    {
        public void Process(BGRepo repo, BGRepo repo2, List<BGMergeModelA> result)
        {
            var localization = repo.Addons.Get<BGAddonLocalization>();
            var localization2 = repo2.Addons.Get<BGAddonLocalization>();
            if (localization == null && localization2 == null) return;
            if (localization == null || localization2 == null)
            {
                //added or deleted
                RemoveLocalizationData(true, true, result);

                if (localization == null) result.Insert(0, new BGMergeLocalizationAdded(repo, repo2, localization2));
                else result.Insert(0, new BGMergeLocalizationDeleted(repo, repo2, localization));
            }
            else
            {
                //both exists
                RemoveLocalizationData(false, false, result);

                //locale added/removed
                LocaleAddedRemoved(repo, repo2, result, localization, localization2);

                //changes in locales
                LocaleDataChanges(repo, repo2, result, localization, localization2);

                //locale added/removed
                ReplaceLocalizationMeta(repo, repo2, result, localization, localization2);
            }
        }

        private void ReplaceLocalizationMeta(BGRepo repo, BGRepo repo2, List<BGMergeModelA> result, BGAddonLocalization localization, BGAddonLocalization localization2)
        {
            for (var i = result.Count - 1; i >= 0; i--)
            {
                var modelA = result[i];
                switch (modelA)
                {
                    case BGMergeMetaAdded metaAdded:
                    {
                        if (metaAdded.Meta is BGMetaLocalizationA addedMeta)
                        {
                            result.RemoveAt(i);
                            result.Add(new BGMergeLocalizationMetaAdded(repo, addedMeta));
                        }

                        break;
                    }
                    case BGMergeEntityChanged entityChanged:
                    {
                        if (entityChanged.Meta is BGMetaLocalizationA) result.RemoveAt(i);
                        break;
                    }
                    case BGMergeEntityAdded entityAdded:
                    {
                        if (entityAdded.Meta is BGMetaLocalizationA) result.RemoveAt(i);
                        break;
                    }
                }
            }

            BGMerger.ForEachMatchingMeta(repo, repo2, (meta, meta2) =>
            {
                if (!(meta is BGMetaLocalizationA localizationA) || !(meta2 is BGMetaLocalizationA localizationA2)) return;

                var added = new List<BGEntity>();
                var entities = new List<BGEntity>();
                var entities2 = new List<BGEntity>();
                BGMerger.Iterate<BGEntity, BGId>(
                    new BGMerger.IteratorForEntities(localizationA).ForEach,
                    new BGMerger.IteratorForEntities(localizationA2).ForEach,
                    t => t.Id,
                    localizationA2.GetEntity,
                    (t, t2) => BGMerger.AreEqual(t, t2, (m, field) => m.GetField(field.Name, false)),
                    t =>
                    {
                        added.Add(t);
                    },
                    t =>
                    {
                    },
                    (t, t2) =>
                    {
                        entities.Add(t);
                        entities2.Add(t2);
                    }
                );
                if (entities.Count > 0) result.Add(new BGMergeLocalizationEntityChanged(localizationA, localizationA2, entities, entities2));
                if (added.Count > 0) result.Add(new BGMergeLocalizationEntityAdded(localizationA, localizationA2, added));
            });
        }

        private static void LocaleAddedRemoved(BGRepo repo, BGRepo repo2, List<BGMergeModelA> result, BGAddonLocalization localization, BGAddonLocalization localization2)
        {
            var locales = localization.Locales;
            var locales2 = localization2.Locales;
            var deleted = locales.Except(locales2, new NameComparer());
            var added = locales2.Except(locales, new NameComparer());
            foreach (var entity in added) result.Add(new BGMergeLocaleAdded(repo, repo2, entity));
            foreach (var entity in deleted) result.Add(new BGMergeLocaleDeleted(repo, repo2, entity));
        }

        private static void LocaleDataChanges(BGRepo repo, BGRepo repo2, List<BGMergeModelA> result, BGAddonLocalization localization, BGAddonLocalization localization2)
        {
            var localeMeta = localization.LocalesMeta;
            var localeMeta2 = localization2.LocalesMeta;
            if (localeMeta != null && localeMeta2 != null)
            {
                // fields
                BGMerger.Iterate<BGField, BGId>(
                    localeMeta.ForEachField,
                    localeMeta2.ForEachField,
                    t => t.Id,
                    fieldId => localeMeta2.GetField(fieldId, false),
                    (t, t2) => string.Equals(t.ConfigToString(), t2.ConfigToString()) && string.Equals(t.Name, t2.Name),
                    t =>
                    {
                        if (t.System || !string.IsNullOrEmpty(t.Addon) || t is BGFieldEntityName) return;
                        result.Add(new BGMergeFieldAdded(repo, t));
                    },
                    t =>
                    {
                        if (t.System || !string.IsNullOrEmpty(t.Addon) || t is BGFieldEntityName) return;
                        result.Add(new BGMergeFieldDeleted(repo2, t));
                    },
                    (t, t2) =>
                    {
                        if (t is BGFieldEntityName) return;
                        result.Add(new BGMergeFieldChanged(t, t2));
                    }
                );

                // entities
                var entities = new List<BGEntity>();
                var entities2 = new List<BGEntity>();
                BGMerger.Iterate<BGEntity, string>(
                    new BGMerger.IteratorForEntities(localeMeta).ForEach,
                    new BGMerger.IteratorForEntities(localeMeta2).ForEach,
                    t => t.Name,
                    entityName => localeMeta2.FindEntity(entity => string.Equals(entityName, entity.Name)),
                    (t, t2) => string.Equals(t.Name, t2.Name),
                    t =>
                    {
                    },
                    t =>
                    {
                    },
                    (t, t2) =>
                    {
                        entities.Add(t);
                        entities2.Add(t2);
                    }
                );
                if (entities.Count > 0) result.Add(new BGMergeLocaleEntityChanged(localeMeta, localeMeta2, entities, entities2));
            }
        }

        private void RemoveLocalizationData(bool removeMetas, bool removeLocalizedFields, List<BGMergeModelA> result)
        {
            for (var i = result.Count - 1; i >= 0; i--)
            {
                var model = result[i];
                var removeIt = removeMetas && model is BGMergeMetaA mergeMetaA && mergeMetaA.Meta is BGMetaLocalizationA;

                if (model is BGMergeFieldA mergeFieldA && mergeFieldA.Field is BGFieldLocaleI) removeIt = true;
                if (removeLocalizedFields && model is BGMergeFieldA fieldA && fieldA.Field is BGFieldLocalizedI) removeIt = true;
                if (model is BGMergeAddonA mergeAddonA && mergeAddonA.Addon is BGAddonLocalization) removeIt = true;

                if (!removeIt && IsSystemData(model)) removeIt = true;

                if (removeIt) result.RemoveAt(i);
            }
        }

        private bool IsSystemData(BGMergeModelA model)
        {
            //remove changes in locales/settings
            var isEntity = model is BGMergeEntityA;
            var isField = model is BGMergeFieldA;
            if (isEntity || isField)
            {
                BGMetaEntity meta = null, meta2 = null;
                if (isEntity)
                {
                    var modelTyped = (BGMergeEntityA)model;
                    meta = modelTyped.Meta;
                    meta2 = modelTyped.Meta2;
                }
                else if (isField)
                {
                    var modelTyped = (BGMergeFieldA)model;
                    meta = modelTyped.Field.Meta;
                }

                if (BGDnaMetaLocalizationSettings.MetaName.Equals(meta.Name) || BGLocalizationDna.FieldLocales.Equals(meta.Name)) return true;
                if (meta2 != null && (BGDnaMetaLocalizationSettings.MetaName.Equals(meta2.Name) || BGLocalizationDna.FieldLocales.Equals(meta2.Name))) return true;
            }

            return false;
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

        private class NameComparer : IEqualityComparer<BGEntity>
        {
            public bool Equals(BGEntity e, BGEntity e2)
            {
                return string.Equals(e.Name, e2.Name);
            }

            public int GetHashCode(BGEntity e)
            {
                return e.Name.GetHashCode();
            }
        }
    }
}