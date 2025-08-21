/*
<copyright file="BGMergerLocalizationChecker.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMergerLocalizationChecker
    {
        public void Check(BGCustomMergerProcessContext context)
        {
            var repo1 = context.repo1;
            var repo2 = context.repo2;
            var addon1 = repo1.Addons.Get<BGAddonLocalization>();
            var addon2 = repo2.Addons.Get<BGAddonLocalization>();
            if (addon1 == null || addon2 == null) return;
            var locales1 = addon1.Locales;
            var localesMeta2 = addon2.LocalesMeta;
            //find out if locales are messed up
            foreach (var locale1 in locales1)
            {
                var locale2ById = localesMeta2.GetEntity(locale1.Id);
                var locale2ByName = localesMeta2.GetEntity(locale1.Name);
                if (locale2ById == null && locale2ByName == null) continue;
                if (locale2ById == null) throw new Exception($"Locale {locale1.Name} has IDs mismatch: {locale1.Id}!={locale2ByName.Id}");
                if (locale2ByName == null) throw new Exception($"Locale {locale1.Name} has names mismatch: {locale1.Name}!={locale2ById.Name}");
                if (locale2ById.Id != locale2ByName.Id) throw new Exception($"Locale={locale1.Name} has IDs mismatch: {locale2ById.Id}!={locale2ByName.Id}");
                if (locale2ById.Name != locale2ByName.Name) throw new Exception($"Locale={locale1.Name} has names mismatch: {locale2ById.Name}!={locale2ByName.Name}");
            }

            BGMergerLocalizationModelsReplacer.ForEachMatchingLocalizationTable(repo1, repo2, (m1, m2) =>
            {
                var fields = BGMerger.GetMatchingFields(m1, m2, field => field is BGFieldLocaleI, (m, f) => m.GetField(f.Name, false));
                foreach (var (field1, field2) in fields)
                {
                    if (field1.Id != field2.Id) throw new Exception($"Field {field1.FullName} has IDs mismatch: {field1.Id}!={field2.Id}");
                }
                fields = BGMerger.GetMatchingFields(m1, m2, field => field is BGFieldLocaleI);
                foreach (var (field1, field2) in fields)
                {
                    if (field1.Name != field2.Name) throw new Exception($"Field {field1.FullName} has names mismatch: {field1.Name}!={field2.Name}");
                }
            });
        }
    }
}