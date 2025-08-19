/*
<copyright file="BGMergeLocaleA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeLocaleA : BGMergeModelA
    {
        private readonly BGEntity locale;

        public BGEntity Locale => locale;

        protected BGMergeLocaleA(BGRepo repo, BGRepo repo2, BGEntity locale) : base(repo, repo2)
        {
            this.locale = locale;
        }

        public override SourceEnum Source => SourceEnum.Addon;

        public override string SourceName => locale.Name;

        public static void UpdateAllFieldValues(BGRepo repo)
        {
            BGMetaLocalizationA.ForEachMeta(repo, meta => meta.ForEachEntity(UpdateFieldValues));
        }

        public static void UpdateFieldValues(BGEntity entity)
        {
            entity.Meta.ForEachField(field =>
            {
                //this call ensures the value is there
                field.GetValue(entity.Id);
            }, field => field is BGFieldLocaleI);
        }
    }
}