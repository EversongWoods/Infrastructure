/*
<copyright file="BGMerger.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public class BGMerger
    {
        private static List<BGCustomMergerI> customMergers;
        private readonly bool showChangedOrder;

        public BGMerger(bool showChangedOrder)
        {
            this.showChangedOrder = showChangedOrder;
        }

        public static List<BGCustomMergerI> CustomMergers
        {
            get
            {
                if (customMergers != null) return customMergers;

                customMergers = new List<BGCustomMergerI>();
                var implementations = BGUtil.GetAllImplementations(typeof(BGCustomMergerI));
                if (implementations == null) return customMergers;

                foreach (var implementation in implementations)
                    try
                    {
                        customMergers.Add((BGCustomMergerI)Activator.CreateInstance(implementation));
                    }
                    catch
                    {
                        //ignore
                    }

                return customMergers;
            }
        }

        public List<BGMergeModelA> Merge(BGRepo repo, BGRepo repo2)
        {
            var result = new List<BGMergeModelA>();

            if (!BGRepo.Ok) throw new BGException("Can not merge: Default database is not loaded");
            if (repo == null || repo2 == null) throw new BGException("Can not merge: One of repos is null");


            ProcessAddons(repo, repo2, result);

            ProcessMetas(repo, repo2, result);

            ProcessFields(repo, repo2, result);

            ProcessViews(repo, repo2, result);

            ProcessEntities(repo, repo2, result);

            ProcessCustom(repo, repo2, result);

            result = result.OrderBy(model => model.Order).ToList();

            return result;
        }

        private void ProcessCustom(BGRepo repo, BGRepo repo2, List<BGMergeModelA> result)
        {
            var context = new BGCustomMergerProcessContext()
            {
                repo1 = repo,
                repo2 = repo2,
                result = new BGMergeResult(result)
            };
            foreach (var merger in CustomMergers) merger.Process(context);
        }

        private void ProcessEntities(BGRepo repo, BGRepo repo2, List<BGMergeModelA> result)
        {
            ForEachMatchingMeta(repo, repo2, (meta, meta2) =>
            {
                var deleted = new List<BGEntity>();
                var added = new List<BGEntity>();
                var changed = new List<BGEntity>();
                var changed2 = new List<BGEntity>();

                var fields = GetMatchingFields(meta, meta2);
                //====================critical section start!!!
                Iterate<BGEntity, BGId>(
                    new IteratorForEntities(meta).ForEach,
                    new IteratorForEntities(meta2).ForEach,
                    t => t.Id,
                    meta2.GetEntity,
                    (entity, entity2) => AreEqual(fields, entity, entity2),
                    t => added.Add(t),
                    t => deleted.Add(t),
                    (t, t2) =>
                    {
                        changed.Add(t);
                        changed2.Add(t2);
                    });
                //=================== critical section end!!!


                if (deleted.Count > 0) result.Add(new BGMergeEntityDeleted(meta, meta2, deleted));
                if (added.Count > 0) result.Add(new BGMergeEntityAdded(meta, meta2, added));
                if (changed.Count > 0) result.Add(new BGMergeEntityChanged<BGId>(meta, meta2, changed, changed2, entity => entity.Id));

                if (IsOrderChangedInternal(
                    meta,
                    meta2,
                    m => m.CountEntities,
                    (m, i) => m.GetEntity(i),
                    (m, id) => m.HasEntity(id)
                )) result.Add(new BGMergeEntityOrderChanged(meta, meta2));
            });
        }


        private void ProcessFields(BGRepo repo, BGRepo repo2, List<BGMergeModelA> result)
        {
            ForEachMatchingMeta(repo, repo2, (meta, meta2) =>
            {
                //fields
                Iterate<BGField, BGId>(
                    meta.ForEachField,
                    meta2.ForEachField,
                    t => t.Id,
                    tkey => meta2.GetField(tkey, false),
                    (t, t2) => BGReplacementUtils.AreFieldTypesEqual(t, t2)
                               && string.Equals(t.ConfigToString(), t2.ConfigToString())
                               && string.Equals(t.Name, t2.Name)
                               && string.Equals(t.Comment, t2.Comment)
                               && string.Equals(t.DefaultValue, t2.DefaultValue)
                               && string.Equals(t.ControllerType, t2.ControllerType),
                    t =>
                    {
                        if (t.System || !string.IsNullOrEmpty(t.Addon)) return;
                        result.Add(new BGMergeFieldAdded(repo, t));
                    },
                    t =>
                    {
                        if (t.System || !string.IsNullOrEmpty(t.Addon)) return;
                        result.Add(new BGMergeFieldDeleted(repo2, t));
                    },
                    (t, t2) =>
                    {
                        if (!BGReplacementUtils.AreFieldTypesEqual(t, t2)) result.Add(new BGMergeFieldTypeChanged(t, t2));
                        else result.Add(new BGMergeFieldChanged(t, t2));
                    });

                //keys
                Iterate<BGKey, BGId>(
                    meta.ForEachKey,
                    meta2.ForEachKey,
                    t => t.Id,
                    tkey => meta2.GetKey(tkey, false),
                    (t, t2) => t.DeepEqual(t2),
                    t =>
                    {
                        if (t.System || !string.IsNullOrEmpty(t.Addon)) return;
                        result.Add(new BGMergeKeyAdded(repo, t));
                    },
                    t =>
                    {
                        if (t.System || !string.IsNullOrEmpty(t.Addon)) return;
                        result.Add(new BGMergeKeyDeleted(repo2, t));
                    },
                    (t, t2) => result.Add(new BGMergeKeyChanged(t, t2))
                );

                //indexes
                Iterate<BGIndex, BGId>(
                    meta.ForEachIndex,
                    meta2.ForEachIndex,
                    t => t.Id,
                    tkey => meta2.GetIndex(tkey, false),
                    (t, t2) => t.DeepEqual(t2),
                    t =>
                    {
                        if (t.System || !string.IsNullOrEmpty(t.Addon)) return;
                        result.Add(new BGMergeIndexAdded(repo, t));
                    },
                    t =>
                    {
                        if (t.System || !string.IsNullOrEmpty(t.Addon)) return;
                        result.Add(new BGMergeIndexDeleted(repo2, t));
                    },
                    (t, t2) => result.Add(new BGMergeIndexChanged(t, t2))
                );


                if (IsOrderChangedInternal(
                    meta,
                    meta2,
                    m => m.CountFields,
                    (m, i) => m.GetField(i),
                    (m, id) => m.HasField(id)
                )) result.Add(new BGMergeFieldOrderChanged(meta, meta2));
            });
        }

        private void ProcessMetas(BGRepo repo, BGRepo repo2, List<BGMergeModelA> result)
        {
            Iterate<BGMetaEntity, BGId>(
                repo.ForEachMeta,
                repo2.ForEachMeta,
                t => t.Id,
                repo2.GetMeta,
                (t, t2) => string.Equals(t.Name, t2.Name)
                           && t.EmptyName == t2.EmptyName
                           && t.UniqueName == t2.UniqueName
                           && t.Singleton == t2.Singleton
                           && t.UserDefinedReadonly == t2.UserDefinedReadonly
                           && t.ControllerType == t2.ControllerType
                           && t.Comment == t2.Comment,
                t =>
                {
                    if (t.System || !string.IsNullOrEmpty(t.Addon)) return;
                    if (t is BGMetaNestedContract) return;
                    result.Add(new BGMergeMetaAdded(repo, t));
                },
                t =>
                {
                    if (t.System || !string.IsNullOrEmpty(t.Addon)) return;
                    if (t is BGMetaNestedContract) return;
                    result.Add(new BGMergeMetaDeleted(repo2, t));
                },
                (t, t2) => result.Add(new BGMergeMetaChanged(t, t2))
            );

            if (IsOrderChangedInternal(
                repo,
                repo2,
                r => r.CountMeta,
                (r, i) => r.GetMeta(i),
                (r, id) => r.HasMeta(id)
            )) result.Add(new BGMergeMetaOrderChanged(repo, repo2));
        }

        private void ProcessViews(BGRepo repo, BGRepo repo2, List<BGMergeModelA> result)
        {
            Iterate<BGMetaView, BGId>(
                repo.ForEachView,
                repo2.ForEachView,
                t => t.Id,
                repo2.GetView,
                (t, t2) => t.DeepEqual(t2),
                t =>
                {
                    if (t.System || !string.IsNullOrEmpty(t.Addon)) return;
                    result.Add(new BGMergeViewAdded(repo, t));
                },
                t =>
                {
                    if (t.System || !string.IsNullOrEmpty(t.Addon)) return;
                    result.Add(new BGMergeViewDeleted(repo2, t));
                },
                (t, t2) => result.Add(new BGMergeViewChanged(t, t2))
            );
        }

        private static void ProcessAddons(BGRepo repo, BGRepo repo2, List<BGMergeModelA> result)
        {
            Iterate<BGAddon, Type>(
                repo.Addons.ForEachAddon,
                repo2.Addons.ForEachAddon,
                t => t.GetType(),
                tkey => repo2.Addons.Get(tkey),
                (t, t2) => string.Equals(t.ConfigToString(), t2.ConfigToString()),
                t => result.Add(new BGMergeAddonAdded(repo, repo2, t)),
                t => result.Add(new BGMergeAddonDeleted(repo, repo2, t)),
                (t, t2) => result.Add(new BGMergeAddonChanged(repo, repo2, t, t2))
            );
        }

        public static void ForEachMatchingMeta(BGRepo repo, BGRepo repo2, Action<BGMetaEntity, BGMetaEntity> action)
        {
            repo.ForEachMeta(meta =>
            {
                if (!repo2.HasMeta(meta.Id)) return;

                var meta2 = repo2.GetMeta(meta.Id);
                action(meta, meta2);
            });
        }

        public static void ForEachMatchingField(BGMetaEntity meta, BGMetaEntity meta2, Action<BGField, BGField> action, Func<BGMetaEntity, BGField, BGField> getMatchingField = null)
        {
            meta.ForEachField(field =>
            {
                var field2 = getMatchingField == null ? meta2.GetField(field.Id, false) : getMatchingField(meta2, field);
                if (field2 == null) return;
                if (!BGReplacementUtils.AreFieldTypesEqual(field, field2)) return;
                action(field, field2);
            });
        }

        public static List<Tuple<BGField, BGField>> GetMatchingFields(BGMetaEntity meta1, BGMetaEntity meta2, Predicate<BGField> filter = null,
            Func<BGMetaEntity, BGField, BGField> getMatchingField = null)
        {
            var result = new List<Tuple<BGField, BGField>>();
            ForEachMatchingField(meta1, meta2, (field, field2) =>
            {
                if (filter != null && !filter(field)) return;
                result.Add(Tuple.Create(field, field2));
            }, getMatchingField);
            return result;
        }


        public static void Iterate<T, TKey>(
            Action<Action<T>> forEach,
            Action<Action<T>> forEach2,
            Func<T, TKey> getKey,
            Func<TKey, T> get2,
            Func<T, T, bool> equal,
            Action<T> newAction,
            Action<T> deletedAction,
            Action<T, T> changedAction) where T : class
        {
            var existent = new HashSet<TKey>();
            forEach(t =>
            {
                var key = getKey(t);
                existent.Add(key);
                var t2 = get2(key);
                if (t2 == null) deletedAction(t);
                else if (!equal(t, t2)) changedAction(t, t2);
            });

            forEach2(t =>
            {
                if (!existent.Contains(getKey(t))) newAction(t);
            });
        }

        private bool IsOrderChangedInternal<T, TChild>(T t1, T t2, Func<T, int> getCount, Func<T, int, TChild> getByIndex, Func<T, BGId, bool> hasChild) where TChild : BGObject
        {
            if (!showChangedOrder) return false;
            return IsOrderChanged(t1, t2, getCount, getByIndex, hasChild);
        }

        public static bool IsOrderChanged<T, TChild>(T t1, T t2, Func<T, int> getCount, Func<T, int, TChild> getByIndex, Func<T, BGId, bool> hasChild) where TChild : BGObject
        {
            var result = false;
            var count = getCount(t1);
            var count2 = getCount(t2);
            var cursor2 = 0;
            for (var i = 0; i < count && cursor2 < count2; i++)
            {
                var obj = getByIndex(t1, i);
                var obj2 = getByIndex(t2, cursor2);
                cursor2++;

                if (obj.Id == obj2.Id) continue;

                // ------------   here the problem starts 
                if (!hasChild(t2, obj.Id))
                    //object is missing in second repo
                    cursor2--;
                else
                {
                    //lets skip all missing objects       
                    while (!hasChild(t1, obj2.Id) && cursor2 < count2)
                    {
                        obj2 = getByIndex(t2, cursor2);
                        cursor2++;
                    }

                    //if object is last- it does not matter if it equal or not
                    if (cursor2 >= count2) break;

                    if (obj.Id != obj2.Id)
                    {
                        result = true;
                        break;
                    }
                }
            }

            return result;
        }

        public static bool AreEqual(BGField field, BGField field2, BGEntity e, BGEntity e2, BGMergeEntityChangedFilter filter)
        {
            if (e == null || e2 == null) return true;
            if (field is BGFieldNested) return true;
            if (!BGReplacementUtils.AreFieldTypesEqual(field, field2)) return true;
            if (filter != null && filter.IsIgnored(field.Id, e.Id)) return true;
            return field.AreStoredValuesEqual(field2, e.Index, e2.Index);

            //=============== BGMergeValueComparer was removed!!!!
//            return BGMergeValueComparer.AreEqual(field.ValueType, field.GetValue(e.Index), field2.GetValue(e2.Index));

/*
            var val = field.ToString(e.Index);
            var val2 = field2.ToString(e2.Index);
            var valNull = string.IsNullOrEmpty(val);
            var valNull2 = string.IsNullOrEmpty(val2);

            if (valNull) return valNull2;
            if (valNull2) return false;

            return string.Equals(val, val2);
*/
        }

        public static bool AreEqual(BGEntity e, BGEntity e2, Func<BGMetaEntity, BGField, BGField> getMatchingField = null, BGMergeEntityChangedFilter filter = null)
        {
            for (var i = 0; i < e.Meta.CountFields; i++)
            {
                var field = e.Meta.GetField(i);
                var field2 = getMatchingField != null ? getMatchingField(e2.Meta, field) : e2.Meta.GetField(field.Id, false);
                if (field2 == null) continue;
                if (!AreEqual(field, field2, e, e2, filter)) return false;
            }

            return true;
            /*
            var equal = true;
            e.Meta.ForEachField(field =>
            {
                if (!equal) return;
                var field2 = getMatchingField != null ? getMatchingField(e2.Meta, field) : e2.Meta.GetField(field.Id, false);
                if (field2 == null) return;
                if (!AreEqual(field, field2, e, e2)) equal = false;
            });
            return equal;
        */
        }

        public static bool AreEqual(List<Tuple<BGField, BGField>> fields, BGEntity entity1, BGEntity entity2)
        {
            var fieldsCount = fields.Count;
            for (var i = 0; i < fieldsCount; i++)
            {
                var (field1, field2) = fields[i];
                if (!AreEqual(field1, field2, entity1, entity2, null)) return false;
            }

            return true;
        }

        public static Dictionary<T, BGEntity> Hash<T>(List<BGEntity> list, Func<BGEntity, T> getKey)
        {
            var id2Entities2 = new Dictionary<T, BGEntity>();
            if (list == null) return id2Entities2;
            foreach (var entity in list) id2Entities2[getKey(entity)] = entity;
            return id2Entities2;
        }

        public class IteratorForEntities
        {
            private readonly BGMetaEntity meta;
            public IteratorForEntities(BGMetaEntity meta) => this.meta = meta;
            public void ForEach(Action<BGEntity> action) => meta.ForEachEntity(action);
        }

        public interface CustomMergeProcessor
        {
            void OnSave(string path, BGRepo repo);
        }
    }
}