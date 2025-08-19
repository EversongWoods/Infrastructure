/*
<copyright file="BGMergeLocaleDeleted.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeLocaleDeleted : BGMergeLocaleA
    {
        public override int Order => 6;

        public BGMergeLocaleDeleted(BGRepo repo, BGRepo repo2, BGEntity locale) : base(repo, repo2, locale)
        {
        }

        public override OperationEnum Operation => OperationEnum.LocaleDeleted;

        public override void Apply()
        {
            var localization = Repo.Addons.Get<BGAddonLocalization>();
            if (localization == null) throw new BGException("Can not retrieve localization addon");

            localization.Delete(Locale.Name);
        }
    }
}