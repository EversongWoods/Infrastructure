/*
<copyright file="BGMergerLocalizationLocaleMetaChanges.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergerLocalizationLocaleMetaChanges
    {
        public void LocaleDataChanges(BGCustomMergerProcessContext context, BGAddonLocalization localization0, BGAddonLocalization localization1, BGAddonLocalization localization2)
        {
            var repo0 = context.repo0;
            var repo1 = context.repo1;
            var repo2 = context.repo2;
            var result = context.result;
            var changes = result.changes;

            var localeMeta1 = localization1.LocalesMeta;
            var localeMeta2 = localization2.LocalesMeta;
            if (localeMeta1 != null && localeMeta2 != null)
            {
                if (repo0 == null)
                {
                    // fields
                    BGMerger.Iterate<BGField, BGId>(
                        localeMeta1.ForEachField,
                        localeMeta2.ForEachField,
                        t => t.Id,
                        fieldId => localeMeta2.GetField(fieldId, false),
                        (t, t2) => string.Equals(t.ConfigToString(), t2.ConfigToString()) && string.Equals(t.Name, t2.Name),
                        t =>
                        {
                            if (t.System || !string.IsNullOrEmpty(t.Addon) || t is BGFieldEntityName) return;
                            changes.Add(new BGMergeFieldAdded(repo1, t));
                        },
                        t =>
                        {
                            if (t.System || !string.IsNullOrEmpty(t.Addon) || t is BGFieldEntityName) return;
                            changes.Add(new BGMergeFieldDeleted(repo2, t));
                        },
                        (t, t2) =>
                        {
                            if (t is BGFieldEntityName) return;
                            changes.Add(new BGMergeFieldChanged(t, t2));
                        }
                    );

                    // entities
                    var entities = new List<BGEntity>();
                    var entities2 = new List<BGEntity>();
                    var fields = BGMerger.GetMatchingFields(localeMeta1, localeMeta2, f => !(f is BGFieldEntityName));
                    BGMerger.Iterate<BGEntity, string>(
                        new BGMerger.IteratorForEntities(localeMeta1).ForEach,
                        new BGMerger.IteratorForEntities(localeMeta2).ForEach,
                        t => t.Name,
                        entityName => localeMeta2.FindEntity(entity => string.Equals(entityName, entity.Name)),
                        (t, t2) => BGMerger.AreEqual(fields, t, t2),
                        t => { },
                        t => { },
                        (t, t2) =>
                        {
                            entities.Add(t);
                            entities2.Add(t2);
                        }
                    );
                    if (entities.Count > 0) changes.Add(new BGMergeLocaleEntityChanged(localeMeta1, localeMeta2, entities, entities2));
                }
                else
                {
                    /*
                    var localeMeta0 = localization0?.LocalesMeta;
                    // fields
                    BGMerger3.Iterate<BGField, BGId>(
                        localeMeta1.ForEachField,
                        localeMeta2.ForEachField,
                        t => !t.System && string.IsNullOrEmpty(t.Addon) && !(t is BGFieldEntityName),
                        t => t.Id,
                        fieldId => localeMeta0?.GetField(fieldId, false),
                        fieldId => localeMeta2.GetField(fieldId, false),
                        (t) => changes.Add(new BGMergeFieldAdded(repo1, t)),
                        t => changes.Add(new BGMergeFieldDeleted(repo2, t)),
                        (t0, t1, t2) => BGMerger3.ProcessMatchingFields(result, t0, t1, t2)
                    );

                    // entities
                    var entities = new List<BGEntity>();
                    var entities2 = new List<BGEntity>();
                    var fields = BGMerger3.GetMatchingFields(localeMeta0, localeMeta1, localeMeta2);
                    var conflicts = new BGMergeConflictEntitiesChanged(localeMeta0, localeMeta1, localeMeta2);
                    BGMerger3.Iterate<BGEntity, string>(
                        new BGMerger.IteratorForEntities(localeMeta1).ForEach,
                        new BGMerger.IteratorForEntities(localeMeta2).ForEach,
                        null,
                        t => t.Name,
                        entityName => localeMeta0?.FindEntity(entity => string.Equals(entityName, entity.Name)),
                        entityName => localeMeta2.FindEntity(entity => string.Equals(entityName, entity.Name)),
                        t => { },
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
                    if (entities.Count > 0) changes.Add(new BGMergeLocaleEntityChanged(localeMeta1, localeMeta2, entities, entities2, conflicts));
                    if (conflicts.Count > 0) result.AddConflict(conflicts);
                */
                }
            }
        }
    }
}