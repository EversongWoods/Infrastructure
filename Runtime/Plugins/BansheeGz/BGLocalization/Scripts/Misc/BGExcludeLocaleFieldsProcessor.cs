/*
<copyright file="BGExcludeLocaleFieldsProcessor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public class BGExcludeLocaleFieldsProcessor : BGLocalizationUglyHacks.ExcludeLocaleFieldsProcessor
    {
        public void Process(BGRepo repo, BGMergeSettingsEntity settings)
        {
            var localizationAddon = repo.Addons.Get<BGAddonLocalization>();
            if (localizationAddon == null) return;
            var currentLocale = localizationAddon.CurrentLocale;
            var localesList = localizationAddon.Locales;
            var fieldsToExclude = new HashSet<string>();
            foreach (var locale in localesList)
            {
                if (locale.Name == currentLocale) continue;
                fieldsToExclude.Add(locale.Name);
            }

            repo.ForEachMeta(meta =>
            {
                if (!settings.IsMetaIncluded(meta.Id)) return;
                if (!(meta is BGMetaLocalizationA)) return;
                var metaSetting = settings.Ensure(meta.Id, true);
                if (!metaSetting.UseIncludedFields)
                {
                    metaSetting.UseIncludedFields = true;
                    for (var i = 0; i < meta.CountFields; i++) metaSetting.AddField(meta.GetField(i).Id);
                }
                for (var i = 0; i < meta.CountFields; i++)
                {
                    var field = meta.GetField(i);
                    if (!fieldsToExclude.Contains(field.Name)) continue;
                    metaSetting.RemoveField(field.Id);
                }
            });
        }
    }
}