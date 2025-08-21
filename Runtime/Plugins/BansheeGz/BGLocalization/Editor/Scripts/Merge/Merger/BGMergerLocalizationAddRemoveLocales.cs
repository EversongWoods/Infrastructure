/*
<copyright file="BGMergerLocalizationAddRemoveLocales.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public class BGMergerLocalizationAddRemoveLocales
    {
        public void LocaleAddedRemoved(BGCustomMergerProcessContext context, BGAddonLocalization localization0, BGAddonLocalization localization1, BGAddonLocalization localization2)
        {
            var repo0 = context.repo0;
            var repo1 = context.repo1;
            var repo2 = context.repo2;
            var result = context.result.changes;

            var locales1 = localization1.Locales;
            var locales2 = localization2.Locales;
            var nameComparer = new NameComparer();
            var deleted = locales1.Except(locales2, nameComparer);
            var added = locales2.Except(locales1, nameComparer);
            if (repo0 != null && localization0 != null)
            {
                var locales0 = localization0.Locales;
                //if base repo have "added" locale- it means that "added" locale was removed in repo1 and no action required 
                var addedTemp = added.ToList();
                for (var i = addedTemp.Count - 1; i >= 0; i--)
                {
                    var addedLocale = addedTemp[i];
                    if (locales0.Contains(addedLocale, nameComparer)) addedTemp.RemoveAt(i);
                }

                added = addedTemp;

                //if base repo does not have "deleted" locale- it means that "deleted" locale was added in repo1 and no action required
                var deletedTemp = deleted.ToList();
                for (var i = deletedTemp.Count - 1; i >= 0; i--)
                {
                    var deletedLocale = deletedTemp[i];
                    if (!locales0.Contains(deletedLocale, nameComparer)) deletedTemp.RemoveAt(i);
                }

                deleted = deletedTemp;
            }

            foreach (var entity in added) result.Add(new BGMergeLocaleAdded(repo1, repo2, entity));
            foreach (var entity in deleted) result.Add(new BGMergeLocaleDeleted(repo1, repo2, entity));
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