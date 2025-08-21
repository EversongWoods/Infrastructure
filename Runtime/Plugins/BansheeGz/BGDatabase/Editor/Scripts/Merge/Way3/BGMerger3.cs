/*
<copyright file="BGMerger3.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMerger3
    {
        private readonly BGRepo repo0;
        private readonly BGRepo repo1;
        private readonly BGRepo repo2;

        public BGRepo Repo0 => repo0;

        public BGRepo Repo1 => repo1;

        public BGRepo Repo2 => repo2;

        public BGMerger3(BGRepo repo0, BGRepo repo1, BGRepo repo2)
        {
            this.repo0 = repo0;
            this.repo1 = repo1;
            this.repo2 = repo2;
        }

        public BGMergeResult Merge()
        {
            var result = new BGMergeResult();
            MergeAddons(result);
            MergeMetas(result);
            MergeViews(result);
            MergeFields(result);
            MergeEntities(result);
            ProcessCustom(result);

            result.SortChanges();

            return result;
        }

        private void ProcessCustom(BGMergeResult result)
        {
            var context = new BGCustomMergerProcessContext()
            {
                repo0 = repo0,
                repo1 = repo1,
                repo2 = repo2,
                result = result
            };
            foreach (var merger in BGMerger.CustomMergers) merger.Process(context);
        }

        private void MergeViews(BGMergeResult result)
        {
            Iterate<BGMetaView, BGId>(
                repo1.ForEachView,
                repo2.ForEachView,
                t => !t.System && string.IsNullOrEmpty(t.Addon),
                t => t.Id,
                repo0.GetView,
                repo2.GetView,
                t => result.Add(new BGMergeViewAdded(repo1, t)),
                t => result.Add(new BGMergeViewDeleted(repo2, t)),
                t => result.AddLocal(new BGMergeViewAdded(repo1, t)),
                t => result.AddLocal(new BGMergeViewDeleted(repo2, t)),
                (t0, t1, t2) =>
                {
                    var matcher = new BGMerger3FieldManager<BGMetaView, BGMerge3ViewChanged.TypeEnum>(result, t0, t1, t2,
                        name => new BGMerge3ViewChanged(t1, t2, name),
                        name => new BGMerge3ViewChanged(t2, t1, name),
                        name => new BGMergeConflictViewChanged(t0, t1, t2, name));

                    matcher.Check(m => m.Name, BGMerge3ViewChanged.TypeEnum.Name);
                    matcher.Check(m => m.ControllerType, BGMerge3ViewChanged.TypeEnum.ControllerType);
                    matcher.Check(m => m.Comment, BGMerge3ViewChanged.TypeEnum.Comment);
                    matcher.Check(m => m.ConfigToString(), BGMerge3ViewChanged.TypeEnum.Config);
                    matcher.Check(m => m.Mappings.MappingsToString(), BGMerge3ViewChanged.TypeEnum.Mappings);
                }
            );
        }

        private void MergeAddons(BGMergeResult result)
        {
            Iterate<BGAddon, Type>(
                repo1.Addons.ForEachAddon,
                repo2.Addons.ForEachAddon,
                null,
                t => t.GetType(),
                tKey => repo0.Addons.Get(tKey),
                tKey => repo2.Addons.Get(tKey),
                t => result.Add(new BGMergeAddonAdded(repo1, repo2, t)),
                t => result.Add(new BGMergeAddonDeleted(repo1, repo2, t)),
                t => result.AddLocal(new BGMergeAddonAdded(repo1, repo2, t)),
                t => result.AddLocal(new BGMergeAddonDeleted(repo1, repo2, t)),
                (t0, t1, t2) =>
                {
                    new BGMerger3FieldManager<BGAddon>(result, t0, t1, t2).Check(
                        m => m.ConfigToString(),
                        () => new BGMergeAddonChanged(repo1, repo2, t1, t2),
                        () => new BGMergeAddonChanged(repo2, repo1, t2, t1),
                        () => new BGMergeConflictAddonChanged(t0, t1, t2)
                    );
                }
            );
        }

        private void MergeMetas(BGMergeResult result)
        {
            Iterate<BGMetaEntity, BGId>(
                repo1.ForEachMeta,
                repo2.ForEachMeta,
                t => !(t is BGMetaNestedContract) && !t.System && string.IsNullOrEmpty(t.Addon),
                t => t.Id,
                repo0.GetMeta,
                repo2.GetMeta,
                t => result.Add(new BGMergeMetaAdded(repo1, t)),
                t => result.Add(new BGMergeMetaDeleted(repo2, t)),
                t => result.AddLocal(new BGMergeMetaAdded(repo1, t)),
                t => result.AddLocal(new BGMergeMetaDeleted(repo2, t)),
                (t0, t1, t2) =>
                {
                    var matcher = new BGMerger3FieldManager<BGMetaEntity, BGMerge3MetaChanged.TypeEnum>(result, t0, t1, t2,
                        name => new BGMerge3MetaChanged(t1, t2, name),
                        name => new BGMerge3MetaChanged(t2, t1, name),
                        name => new BGMergeConflictMetaChanged(t0, t1, t2, name)
                    );

                    matcher.Check(m => m.Name, BGMerge3MetaChanged.TypeEnum.Name);
                    matcher.Check(m => m.ControllerType, BGMerge3MetaChanged.TypeEnum.ControllerType);
                    matcher.Check(m => m.Comment, BGMerge3MetaChanged.TypeEnum.Comment);
                    matcher.Check(m => m.UserDefinedReadonly, BGMerge3MetaChanged.TypeEnum.UserDefinedReadonly);
                    matcher.Check(m => m.EmptyName, BGMerge3MetaChanged.TypeEnum.EmptyName);
                    matcher.Check(m => m.UniqueName, BGMerge3MetaChanged.TypeEnum.UniqueName);
                }
            );
            CheckOrder(repo0, repo1, repo2, r => r.CountMeta, (r, i) => r.GetMeta(i), (r, id) => r.HasMeta(id),
                () => result.Add(new BGMergeMetaOrderChanged(repo1, repo2)),
                () => result.Add(new BGMergeMetaOrderChanged(repo2, repo1)),
                () => result.AddConflict(new BGMergeConflictMetaOrder(repo1, repo2)));
        }

        private void MergeFields(BGMergeResult result)
        {
            BGMerger.ForEachMatchingMeta(repo1, repo2, (m1, m2) =>
            {
                var m0 = repo0.GetMeta(m1.Id);

                //fields
                Iterate<BGField, BGId>(
                    m1.ForEachField,
                    m2.ForEachField,
                    t => !t.System && string.IsNullOrEmpty(t.Addon),
                    t => t.Id,
                    tKey => m0?.GetField(tKey, false),
                    tKey => m2.GetField(tKey, false),
                    t => result.Add(new BGMergeFieldAdded(repo1, t)),
                    t => result.Add(new BGMergeFieldDeleted(repo2, t)),
                    t => result.AddLocal(new BGMergeFieldAdded(repo1, t)),
                    t => result.AddLocal(new BGMergeFieldDeleted(repo2, t)),
                    (t0, t1, t2) => ProcessMatchingFields(result, t0, t1, t2));

                //keys
                Iterate<BGKey, BGId>(
                    m1.ForEachKey,
                    m2.ForEachKey,
                    t => !t.System && string.IsNullOrEmpty(t.Addon),
                    t => t.Id,
                    tKey => m0?.GetKey(tKey, false),
                    tKey => m2.GetKey(tKey, false),
                    t => result.Add(new BGMergeKeyAdded(repo1, t)),
                    t => result.Add(new BGMergeKeyDeleted(repo2, t)),
                    t => result.AddLocal(new BGMergeKeyAdded(repo1, t)),
                    t => result.AddLocal(new BGMergeKeyDeleted(repo2, t)),
                    (t0, t1, t2) =>
                    {
                        var matcher = new BGMerger3FieldManager<BGKey, BGMerge3KeyChanged.TypeEnum>(result, t0, t1, t2,
                            name => new BGMerge3KeyChanged(t1, t2, name),
                            name => new BGMerge3KeyChanged(t2, t1, name),
                            name => new BGMergeConflictKeyChanged(t0, t1, t2, name)
                        );
                        matcher.Check(m => m.Name, BGMerge3KeyChanged.TypeEnum.Name);
                        matcher.Check(m => m.ControllerType, BGMerge3KeyChanged.TypeEnum.ControllerType);
                        matcher.Check(m => m.Comment, BGMerge3KeyChanged.TypeEnum.Comment);
                        matcher.Check(m => m.ConfigToString(), BGMerge3KeyChanged.TypeEnum.Config);
                    });

                //indexes
                Iterate<BGIndex, BGId>(
                    m1.ForEachIndex,
                    m2.ForEachIndex,
                    t => !t.System && string.IsNullOrEmpty(t.Addon),
                    t => t.Id,
                    tKey => m0?.GetIndex(tKey, false),
                    tKey => m2.GetIndex(tKey, false),
                    t => result.Add(new BGMergeIndexAdded(repo1, t)),
                    t => result.Add(new BGMergeIndexDeleted(repo2, t)),
                    t => result.AddLocal(new BGMergeIndexAdded(repo1, t)),
                    t => result.AddLocal(new BGMergeIndexDeleted(repo2, t)),
                    (t0, t1, t2) =>
                    {
                        var matcher = new BGMerger3FieldManager<BGIndex, BGMerge3IndexChanged.TypeEnum>(result, t0, t1, t2,
                            name => new BGMerge3IndexChanged(t1, t2, name),
                            name => new BGMerge3IndexChanged(t2, t1, name),
                            name => new BGMergeConflictIndexChanged(t0, t1, t2, name)
                        );
                        matcher.Check(m => m.Name, BGMerge3IndexChanged.TypeEnum.Name);
                        matcher.Check(m => m.ControllerType, BGMerge3IndexChanged.TypeEnum.ControllerType);
                        matcher.Check(m => m.Comment, BGMerge3IndexChanged.TypeEnum.Comment);
                        matcher.Check(m => m.ConfigToString(), BGMerge3IndexChanged.TypeEnum.Config);
                    });

                CheckOrder(m0, m1, m2, r => r.CountFields, (r, i) => r.GetField(i), (r, id) => r.HasField(id),
                    () => result.Add(new BGMergeFieldOrderChanged(m1, m2)),
                    () => result.Add(new BGMergeFieldOrderChanged(m2, m1)),
                    () => result.AddConflict(new BGMergeConflictFieldOrder(m1, m2)));
            });
        }

        private void MergeEntities(BGMergeResult result)
        {
            BGMerger.ForEachMatchingMeta(repo1, repo2, (m1, m2) =>
            {
                var m0 = repo0.GetMeta(m1.Id);

                var fields = GetMatchingFields(m0, m1, m2);
                if (fields.Count == 0) return;

                var deleted = new List<BGEntity>();
                var added = new List<BGEntity>();
                var changed = new List<BGEntity>();
                var changed2 = new List<BGEntity>();

                var deletedLocal = new List<BGEntity>();
                var addedLocal = new List<BGEntity>();
                var changedLocal = new List<BGEntity>();
                var changed2Local = new List<BGEntity>();

                var conflicts = new BGMergeConflictEntitiesChanged(m0, m1, m2);
                var filter = new BGMergeEntityChangedFilterDefault(conflicts);
                var filterLocal = new BGMergeEntityChangedFilterDefault(conflicts);

                Iterate<BGEntity, BGId>(
                    new BGMerger.IteratorForEntities(m1).ForEach,
                    new BGMerger.IteratorForEntities(m2).ForEach,
                    null,
                    t => t.Id,
                    tKey => m0?.GetEntity(tKey),
                    m2.GetEntity,
                    t => added.Add(t),
                    t => deleted.Add(t),
                    t => addedLocal.Add(t),
                    t => deletedLocal.Add(t),
                    (t0, t1, t2) =>
                    {
                        ProcessMatchingEntities(fields, t0, t1, t2, filter, filterLocal, () =>
                            {
                                changed.Add(t1);
                                changed2.Add(t2);
                            }, () =>
                            {
                                changedLocal.Add(t1);
                                changed2Local.Add(t2);
                            },
                            (f0, f1, f2) => conflicts.Add(new BGMergeConflictEntityChanged(f0, f1, f2, t0, t1, t2)));
                    });

                if (deleted.Count > 0) result.Add(new BGMergeEntityDeleted(m1, m2, deleted) { DisableApply = true });
                if (added.Count > 0) result.Add(new BGMergeEntityAdded(m1, m2, added) { DisableApply = true });
                if (changed.Count > 0)
                    result.Add(new BGMergeEntityChanged<BGId>(m1, m2, changed, changed2, entity => entity.Id, filter)
                    {
                        DisableApply = true,
                    });

                if (deletedLocal.Count > 0) result.AddLocal(new BGMergeEntityDeleted(m2, m1, deletedLocal) { DisableApply = true });
                if (addedLocal.Count > 0) result.AddLocal(new BGMergeEntityAdded(m2, m1, addedLocal) { DisableApply = true });
                if (changedLocal.Count > 0)
                    result.AddLocal(new BGMergeEntityChanged<BGId>(m2, m1, changedLocal, changed2Local, entity => entity.Id, filterLocal)
                    {
                        DisableApply = true,
                    });

                if (conflicts.Count > 0) result.AddConflict(conflicts);

                CheckOrder(m0, m1, m2, r => r.CountEntities, (r, i) => r.GetEntity(i), (r, id) => r.HasEntity(id),
                    () => result.Add(new BGMergeEntityOrderChanged(m1, m2)),
                    () => result.Add(new BGMergeEntityOrderChanged(m2, m1)),
                    () => result.AddConflict(new BGMergeConflictEntityOrder(m1, m2)));
            });
        }

        public static void ProcessMatchingEntities(List<Tuple<BGField, BGField, BGField>> fields, BGEntity t0, BGEntity t1, BGEntity t2,
            BGMergeEntityChangedFilterDefault filter, BGMergeEntityChangedFilterDefault filterLocal,
            Action addChange, Action addLocalChange, Action<BGField, BGField, BGField> addConflict
        )
        {
            var addToChanges = false;
            var addToLocalChanges = false;
            foreach (var (f0, f1, f2) in fields)
            {
                if (!f1.AreStoredValuesEqual(f2, t1.Index, t2.Index))
                {
                    var isConflict = false;
                    if (t0 == null) isConflict = true;
                    else
                    {
                        var f1Changed = !f1.AreStoredValuesEqual(f0, t1.Index, t0.Index);
                        var f2Changed = !f2.AreStoredValuesEqual(f0, t2.Index, t0.Index);
                        if (f1Changed && f2Changed) isConflict = true;
                        else
                        {
                            if (f2Changed)
                            {
                                addToChanges = true;
                                filter.AddTarget(f1.Id, t1.Id);
                            }
                            else if (f1Changed)
                            {
                                addToLocalChanges = true;
                                filterLocal.AddTarget(f1.Id, t1.Id);
                            }
                        }
                    }

                    if (isConflict) addConflict(f0, f1, f2);
                }
            }

            if (addToChanges) addChange();
            if (addToLocalChanges) addLocalChange();
        }

        public static List<Tuple<BGField, BGField, BGField>> GetMatchingFields(BGMetaEntity m0, BGMetaEntity m1, BGMetaEntity m2,
            Func<BGMetaEntity, BGField, BGField> getMatchingField = null)
        {
            var fields = new List<Tuple<BGField, BGField, BGField>>();
            BGMerger.ForEachMatchingField(m1, m2, (f1, f2) => fields.Add(
                    Tuple.Create(getMatchingField == null ? m0?.GetField(f1.Id, false) : getMatchingField(m0, f1), f1, f2)),
                getMatchingField);
            return fields;
        }

        public static void Iterate<T, TKey>(
            Action<Action<T>> forEach1,
            Action<Action<T>> forEach2,
            Predicate<T> forEachFilter,
            Func<T, TKey> getKey,
            Func<TKey, T> get0,
            Func<TKey, T> get2,
            Action<T> newAction,
            Action<T> deletedAction,
            Action<T> newLocalAction,
            Action<T> deletedLocalAction,
            Action<T, T, T> matchingAction) where T : class
        {
            var existent = new HashSet<TKey>();
            forEach1(t1 =>
            {
                if (forEachFilter != null && !forEachFilter(t1)) return;
                var key = getKey(t1);
                existent.Add(key);
                var t0 = get0(key);
                var t2 = get2(key);
                if (t2 == null)
                {
                    if (t0 != null) deletedAction(t1);
                    else newLocalAction(t1);
                }
                else matchingAction(t0, t1, t2);
            });

            forEach2(t2 =>
            {
                if (forEachFilter != null && !forEachFilter(t2)) return;
                var t2Key = getKey(t2);
                if (!existent.Contains(t2Key))
                {
                    var t0 = get0(t2Key);
                    if (t0 == null) newAction(t2);
                    else deletedLocalAction(t2);
                }
            });
        }

        public static void ProcessMatchingFields(BGMergeResult result, BGField t0, BGField t1, BGField t2)
        {
            var matcher = new BGMerger3FieldManager<BGField, BGMerge3FieldChanged.TypeEnum>(result, t0, t1, t2,
                name => new BGMerge3FieldChanged(t1, t2, name),
                name => new BGMerge3FieldChanged(t2, t1, name),
                name => new BGMergeConflictFieldChanged(t0, t1, t2, name));
            if (matcher.Check(
                    m => m.GetType(),
                    () => new BGMergeFieldTypeChanged(t1, t2),
                    () => new BGMergeFieldTypeChanged(t2, t1),
                    () => new BGMergeConflictFieldTypeChanged(t0, t1, t2)
                ) == BGMerger3FieldManager.ChangeCheckResultEnum.NoAction
            )
            {
                matcher.Check(m => m.Name, BGMerge3FieldChanged.TypeEnum.Name);
                matcher.Check(m => m.ControllerType, BGMerge3FieldChanged.TypeEnum.ControllerType);
                matcher.Check(m => m.Comment, BGMerge3FieldChanged.TypeEnum.Comment);
                matcher.Check(m => m.UserDefinedReadonly, BGMerge3FieldChanged.TypeEnum.UserDefinedReadonly);
                matcher.Check(m => m.DefaultValue, BGMerge3FieldChanged.TypeEnum.DefaultValue);
                matcher.Check(m => m.CustomStringFormatterTypeAsString, BGMerge3FieldChanged.TypeEnum.CustomStringFormatter);
                matcher.Check(m => m.ConfigToString(), BGMerge3FieldChanged.TypeEnum.Config);
            }
        }

        private static void CheckOrder<T, TChild>(T t0, T t1, T t2,
            Func<T, int> getCount, Func<T, int, TChild> getByIndex, Func<T, BGId, bool> hasChild,
            Action addChange,
            //how to handle local change?
            Action addLocalChange,
            Action addConflict
        ) where TChild : BGObject
        {
            var changed12 = BGMerger.IsOrderChanged(t1, t2, getCount, getByIndex, hasChild);
            if (!changed12) return;
            if (t0 == null) addConflict();
            else
            {
                var changed01 = BGMerger.IsOrderChanged(t0, t1, getCount, getByIndex, hasChild);
                var changed02 = BGMerger.IsOrderChanged(t0, t2, getCount, getByIndex, hasChild);
                if (changed01 && changed02) addConflict();
                else addChange();
            }
        }
    }
}