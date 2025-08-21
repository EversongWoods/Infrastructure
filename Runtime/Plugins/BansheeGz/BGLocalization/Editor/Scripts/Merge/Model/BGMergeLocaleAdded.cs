/*
<copyright file="BGMergeLocaleAdded.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeLocaleAdded : BGMergeLocaleA
    {
        public BGMergeLocaleAdded(BGRepo repo, BGRepo repo2, BGEntity locale) : base(repo, repo2, locale)
        {
        }

        public override OperationEnum Operation => OperationEnum.LocaleAdded;

        public override int Order => 5;

        public override void Apply()
        {
            var localization = Repo.Addons.Get<BGAddonLocalization>();
            if (localization == null) throw new BGException("Can not retrieve localization addon");

            var dna = new BGLocalizationDna();
            dna.Bind(Repo);
            var dna2 = new BGLocalizationDna();
            dna2.Bind(Repo2);

            var localeName = Locale.Name;
            if (localization.Find(localeName) != null) throw new BGException("Locale $ already exist", localeName);

            //this code partially copied from BGAddonLocalization.Add(string locale)- we try to keep ids here
            var localizationSettingsEntity = dna.Settings.Meta[0];
            var localesMeta = dna.Locale.NestedDnaMeta.MetaAs<BGMetaNested>();
            var localeEntity = localesMeta.NewEntity(Locale.Id);
            localesMeta.OwnerRelation.SetValue(localeEntity.Index, localizationSettingsEntity);
            localeEntity.Name = localeName;

            if (BGRepo.DefaultRepo(Repo) && BGLocalizationReposCache.IsLoaded(localeName)) BGLocalizationReposCache.Unload(localeName);
            BGMetaLocalizationA.ForEachMeta(Repo, meta =>
            {
                BGField field2 = null;

                var meta2 = Repo2.GetMeta(meta.Id);
                if (meta2 != null) field2 = meta2.GetField(localeName, false);

                if (field2 != null)
                {
                    var field = BGField.Create(meta, meta.FieldType.FullName, field2.Id, localeName, "", true, null, null, false);
                    //we need this call to avoid field to try to load values from disk
                    if (BGRepo.DefaultRepo(field.Meta.Repo) && field is BGFieldLocaleI localeI) localeI.EnsureStore();
                    //copy values
                    meta.ForEachEntity(entity =>
                    {
                        var entity2 = meta2.GetEntity(entity.Id);
                        if (entity2 == null) return;
                        field.CopyValue(field2, entity2.Id, entity2.Index, entity.Id);
                    });
                }
                else BGUtil.Create<BGField>(meta.FieldType, false, meta, localeName).System = true;
            });

            if (BGRepo.DefaultRepo(Repo) && !BGLocalizationReposCache.IsLoaded(localeName))
            {
                var delegateRepo = BGLocalizationReposCache.Load(localization.Structure, new BGLocalizationLoadingContext(localeName));
                if (delegateRepo.CountMeta > 0)
                {
                    //this can happen if file with locale data is present
                    for (var i = delegateRepo.CountMeta - 1; i >= 0; i--) delegateRepo.GetMeta(i).Delete();
                }
                //sync
                BGMetaLocalizationA.ForEachMeta(Repo, meta =>
                {
                    var field = meta.GetField(localeName);
                    BGLocalizationSaveManager.Sync(delegateRepo, field);
                });
            }

            //probably this is outdated call, which can be removed
            UpdateAllFieldValues(Repo);
        }
    }
}