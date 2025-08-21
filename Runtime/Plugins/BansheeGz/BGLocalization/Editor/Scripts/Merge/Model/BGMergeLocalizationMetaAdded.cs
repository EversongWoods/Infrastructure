/*
<copyright file="BGMergeLocalizationMetaAdded.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeLocalizationMetaAdded : BGMergeMetaAdded
    {
        public BGMergeLocalizationMetaAdded(BGRepo repo, BGMetaLocalizationA meta) : base(repo, meta)
        {
            var localization = repo.Addons.Get<BGAddonLocalization>();
            FieldFilter = field =>
            {
                if (field is BGFieldEntityName) return true;
                return localization.Find(field.Name) != null;
            };
            if (BGRepo.DefaultRepo(repo))
            {
                OnAfterFieldCreated = field =>
                {
                    if (!(field is BGFieldLocaleI)) return;
                    if (!BGLocalizationReposCache.IsLoaded(field.Name)) return;
                    BGLocalizationReposCache.ForEachLoadedLocale((locale, delegateRepo) =>
                    {
                        if (field.Name != locale) return;
                        BGLocalizationSaveManager.Sync(delegateRepo, field);
                    });
                };
            }
        }
    }
}