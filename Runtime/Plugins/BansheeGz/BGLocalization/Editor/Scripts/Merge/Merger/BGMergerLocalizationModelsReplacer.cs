/*
<copyright file="BGMergerLocalizationModelsReplacer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergerLocalizationModelsReplacer
    {
        public void ReplaceLocalizationMeta(BGCustomMergerProcessContext context)
        {
            // Replace(context);
            ReplaceMetaAdded(context);
        }

        private void ReplaceMetaAdded(BGCustomMergerProcessContext context)
        {
            var result = context.result;
            var changes = result.changes;

            for (var i = changes.Count - 1; i >= 0; i--)
            {
                var modelA = changes[i];
                switch (modelA)
                {
                    case BGMergeMetaAdded metaAdded:
                    {
                        if (metaAdded.Meta is BGMetaLocalizationA addedMeta)
                        {
                            changes.RemoveAt(i);
                            changes.Add(new BGMergeLocalizationMetaAdded(context.repo1, addedMeta));
                        }
                        break;
                    }
                }
            }
        }


        /*
        private static void Replace(BGCustomMergerProcessContext context)
        {
            var repo0 = context.repo0;
            var repo1 = context.repo1;
            var repo2 = context.repo2;
            var result = context.result;

            var changes = result.changes;
            RemoveLocalizationChanges(changes, repo1);
            // RemoveLocalizationConflicts(result.conflicts);

            var addon1 = repo1.Addons.Get<BGAddonLocalization>();
            var locales = new HashSet<string>();
            if (addon1 != null)
            {
                foreach (var locale in addon1.Locales) locales.Add(locale.Name);
            }

            ForEachMatchingLocalizationTable(repo1, repo2, (m1, m2) =>
            {
                var added = new List<BGEntity>();
                var entities = new List<BGEntity>();
                var entities2 = new List<BGEntity>();
                if (repo0 == null)
                {
                    var fields = BGMerger.GetMatchingFields(m1, m2, null,
                        (m, field) => locales.Contains(field.Name) ? m.GetField(field.Name, false) : m.GetField(field.Id, false));
                    BGMerger.Iterate<BGEntity, BGId>(
                        new BGMerger.IteratorForEntities(m1).ForEach,
                        new BGMerger.IteratorForEntities(m2).ForEach,
                        t => t.Id,
                        m2.GetEntity,
                        (t, t2) => BGMerger.AreEqual(fields, t, t2),
                        t => added.Add(t),
                        t => { },
                        (t, t2) =>
                        {
                            entities.Add(t);
                            entities2.Add(t2);
                        }
                    );
                    if (entities.Count > 0) changes.Add(new BGMergeLocalizationEntityChanged(m1, m2, entities, entities2));
                    if (added.Count > 0) changes.Add(new BGMergeLocalizationEntityAdded(m1, m2, added));
                }
                else
                {
                    var m0 = (BGMetaLocalizationA)repo0.GetMeta(m1.Id);
                    var fields = BGMerger3.GetMatchingFields(m0, m1, m2, (m, f) =>
                    {
                        if (m == null) return null;
                        if (locales.Contains(f.Name)) return m.GetField(f.Name, false);
                        return m.GetField(f.Id, false);
                    });
                    var conflicts = new BGMergeConflictEntitiesChanged(m0, m1, m2);
                    BGMerger3.Iterate<BGEntity, BGId>(
                        new BGMerger.IteratorForEntities(m1).ForEach,
                        new BGMerger.IteratorForEntities(m2).ForEach,
                        null,
                        t => t.Id,
                        id => m0?.GetEntity(id),
                        m2.GetEntity,
                        t => added.Add(t),
                        t => { },
                        (t0, t1, t2) =>
                        {
                            BGMerger3.ProcessMatchingEntities(fields, t0, t1, t2, () =>
                            {
                                entities.Add(t1);
                                entities2.Add(t2);
                            }, (f1, f2) =>
                            {
                                conflicts.Add(new BGMergeConflictEntityChanged(f1, f2, t1, t2));
                            });
                        }
                    );
                    if (added.Count > 0) changes.Add(new BGMergeLocalizationEntityAdded(m1, m2, added));
                    if (entities.Count > 0) changes.Add(new BGMergeLocalizationEntityChanged(m1, m2, entities, entities2, conflicts));
                    if (conflicts.Count > 0) result.AddConflict(conflicts);
                }
            });
        }

        private static void RemoveLocalizationChanges(List<BGMergeModelA> changes, BGRepo repo1)
        {
            for (var i = changes.Count - 1; i >= 0; i--)
            {
                var modelA = changes[i];
                switch (modelA)
                {
                    case BGMergeMetaAdded metaAdded:
                    {
                        if (metaAdded.Meta is BGMetaLocalizationA addedMeta)
                        {
                            changes.RemoveAt(i);
                            changes.Add(new BGMergeLocalizationMetaAdded(repo1, addedMeta));
                        }

                        break;
                    }
                    case BGMergeEntityChanged entityChanged:
                    {
                        if (entityChanged.Meta is BGMetaLocalizationA) changes.RemoveAt(i);
                        break;
                    }
                    case BGMergeEntityAdded entityAdded:
                    {
                        if (entityAdded.Meta is BGMetaLocalizationA) changes.RemoveAt(i);
                        break;
                    }
                }
            }
        }
        */


        public static void ForEachMatchingLocalizationTable(BGRepo repo1, BGRepo repo2, Action<BGMetaLocalizationA, BGMetaLocalizationA> action)
        {
            BGMerger.ForEachMatchingMeta(repo1, repo2, (meta, meta2) =>
            {
                if (!(meta is BGMetaLocalizationA m1) || !(meta2 is BGMetaLocalizationA m2)) return;
                action(m1, m2);
            });
        }

        /*
        private void RemoveLocalizationConflicts(List<BGMergeConflictA> conflicts)
        {
            for (var i = conflicts.Count - 1; i >= 0; i--)
            {
                var conflict = conflicts[i];
                switch (conflict)
                {
                    case BGMergeConflictEntitiesChanged entitiesChangedConflict:
                    {
                        if (entitiesChangedConflict.Meta is BGMetaLocalizationA) conflicts.RemoveAt(i);
                        break;
                    }
                }
            }
        }
    */
    }
}