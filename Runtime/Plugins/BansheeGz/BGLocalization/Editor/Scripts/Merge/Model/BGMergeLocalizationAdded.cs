/*
<copyright file="BGMergeLocalizationAdded.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeLocalizationAdded : BGMergeAddonA
    {
        public BGMergeLocalizationAdded(BGRepo repo, BGRepo repo2, BGAddonLocalization addon) : base(repo, repo2, addon)
        {
        }

        public override OperationEnum Operation => OperationEnum.Added;

        public override void Apply()
        {
            if(BGRepo.DefaultRepo(Repo)) BGLocalizationReposCache.Unload();
            var addon = new BGAddonLocalization();
            // addon.OnBeforeAdd(Repo);
            
            //try to keep IDs
            if (Repo.HasMeta(BGDnaMetaLocalizationSettings.MetaName))
                throw new BGException("Can not activate addon: meta with name $ already exists! Please rename this meta before enabling localization addon", BGDnaMetaLocalizationSettings.MetaName);
            if (Repo.HasMeta(BGLocalizationDna.FieldLocales))
                throw new BGException("Can not activate addon: meta with name $ already exists! Please rename this meta before enabling localization addon", BGLocalizationDna.FieldLocales);

            var localizationMeta2 = Repo2.GetMeta(BGDnaMetaLocalizationSettings.MetaName);
            var localizationMeta = localizationMeta2.CloneTo(Repo ,null,null,false);
            if (localizationMeta2.CountEntities > 0)
            {
                var row = localizationMeta2.GetEntity(0);
                localizationMeta.NewEntity(row.Id).Name = row.Name;
            }
            var localeMeta = Repo2.GetMeta(BGLocalizationDna.FieldLocales);
            localeMeta.CloneTo(Repo, null, null, false);
            
            

            Repo.Addons.Add(addon);
        }
    }
}