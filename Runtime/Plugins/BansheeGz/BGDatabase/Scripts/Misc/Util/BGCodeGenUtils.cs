/*
<copyright file="BGCodeGenUtils.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
#if !BG_SA
using Object = UnityEngine.Object;
#endif

namespace Origine.BGDatabase
{
    /// <summary>
    /// This class is used by generated code
    /// </summary>
    public static class BGCodeGenUtils
    {
        //multi-threaded environment in read-only database mode 
        public static bool MultiThreadedEnvironment;
        private static readonly List<BGEntity> reusableList = new List<BGEntity>();

        //=========================================================================
        //                          Public utilities
        //=========================================================================
        /// <summary>
        /// Get meta from default repo
        /// </summary>
        public static T GetMeta<T>(BGId metaId, Action onUnload) where T : BGMetaEntity
        {
            var meta = BGRepo.I.GetMeta<T>(metaId);
            if (meta == null)
            {
                Debug.Log($"[BGDatabase CodeGen addon ERROR]: Can not find a meta with ID={metaId}");
                return null;
            }

            // meta.OnUnload += m => onUnload();
            new UnloadEventHelper(meta, onUnload);
            return meta;
        }

        public static T GetMeta<T>(BGId metaId) where T : BGMetaEntity
        {
            var meta = BGRepo.I.GetMeta<T>(metaId);
            if (meta == null) Debug.Log($"[BGDatabase CodeGen addon ERROR]: Can not find a meta with ID={metaId}");
            return meta;
        }

        /// <summary>
        /// Get the field from provided meta
        /// </summary>
        public static T GetField<T>(BGMetaEntity meta, BGId fieldId, Action onUnload) where T : BGField
        {
            var field = (T)meta.GetField(fieldId);
            if (field == null)
            {
                Debug.Log($"[BGDatabase CodeGen addon ERROR]: Can not find a field with ID={fieldId}, meta={meta.Name}");
                return null;
            }

            // field.OnUnload += m => onUnload();
            if (onUnload != null) new UnloadEventHelper(field, onUnload);
            return field;
        }

        public static T GetField<T>(BGMetaEntity meta, BGId fieldId) where T : BGField
        {
            var field = meta.GetField(fieldId, false) as T;
            if (field == null) Debug.Log($"[BGDatabase CodeGen addon ERROR]: Can not find a field with ID={fieldId}, meta={meta.Name}");
            return field;
        }

        /// <summary>
        /// Get the key from provided meta
        /// </summary>
        public static BGKey GetKey(BGMetaEntity meta, BGId keyId, Action onUnload)
        {
            var key = meta.GetKey(keyId);
            if (key == null)
            {
                Debug.Log($"[BGDatabase CodeGen addon ERROR]: Can not find a key with ID={keyId}, meta={meta.Name}");
                return null;
            }

            // key.OnUnload += m => onUnload();
            new UnloadEventHelper(key, onUnload);
            return key;
        }

        public static BGKey GetKey(BGMetaEntity meta, BGId keyId)
        {
            var key = meta.GetKey(keyId);
            if (key == null) Debug.Log($"[BGDatabase CodeGen addon ERROR]: Can not find a key with ID={keyId}, meta={meta.Name}");
            return key;
        }

        /// <summary>
        /// Get the index from provided meta
        /// </summary>
        public static BGIndex GetIndex(BGMetaEntity meta, BGId indexId, Action onUnload)
        {
            var index = meta.GetIndex(indexId);
            if (index == null)
            {
                Debug.Log($"[BGDatabase CodeGen addon ERROR]: Can not find an index with ID={indexId}, meta={meta.Name}");
                return null;
            }

            // index.OnUnload += m => onUnload();
            new UnloadEventHelper(index, onUnload);
            return index;
        }

        public static BGIndex GetIndex(BGMetaEntity meta, BGId indexId)
        {
            var index = meta.GetIndex(indexId);
            if (index == null) Debug.Log($"[BGDatabase CodeGen addon ERROR]: Can not find an index with ID={indexId}, meta={meta.Name}");
            return index;
        }

        /// <summary>
        /// Get the nested field value from provided meta
        /// </summary>
        public static List<T> GetNested<T>(BGFieldNested fieldNested, int entityIndex) where T : BGEntity
        {
            /*
            var val = fieldNested[entityIndex];
            if (val == null || val.Count == 0) return null;
            var result = new List<T>(val.Count);
            for (var i = 0; i < val.Count; i++) result.Add((T)val[i]);
            return result;
        */
            return fieldNested.OwnerRelation.GetRelatedInGeneric<T>(fieldNested.Meta.FindEntityId(entityIndex));
        }

        /// <summary>
        /// Get the nested field value from provided meta and fill result list
        /// </summary>
        public static List<T> GetNested<T>(BGFieldNested fieldNested, int entityIndex, List<T> result) where T : BGEntity
        {
            // return fieldNested.NestedMetaAsNested.GetNestedGeneric(fieldNested.Meta[entityIndex], result);
            return fieldNested.OwnerRelation.GetRelatedInGeneric(fieldNested.Meta.FindEntityId(entityIndex), result);
        }


        /// <summary>
        /// Get inbound relation  value from provided relation field
        /// </summary>
        public static List<T> GetRelatedInbound<T>(BGAbstractRelationI relation, BGId id) where T : BGEntity
        {
            var value = relation.GetRelatedIn(id, MultiThreadedEnvironment ? null : reusableList);
            if (value.Count == 0) return null;
            var result = new List<T>(value.Count);
            for (var i = 0; i < value.Count; i++) result.Add((T)value[i]);
            ClearReusableEntityList();
            return result;
        }

        /// <summary>
        /// Get inbound relation  value from provided relation field
        /// </summary>
        public static List<T> GetRelatedInbound<T>(BGAbstractRelationI relation, BGId id, List<T> result) where T : BGEntity => relation.GetRelatedInGeneric(id, result);

        /// <summary>
        /// Get inbound relation first value from provided relation field
        /// </summary>
        public static T GetRelatedInboundFirst<T>(BGAbstractRelationI relation, BGId id) where T : BGEntity
        {
            var value = relation.GetRelatedIn(id, MultiThreadedEnvironment ? null : reusableList);
            if (value.Count == 0) return null;
            var result = value[0];
            ClearReusableEntityList();
            return (T)result;
        }


        /// <summary>
        /// Find entities for provided table
        /// </summary>
        public static void ForEachEntity<T>(BGMetaEntity meta, Action<T> action, Predicate<T> filter = null, Comparison<T> sort = null) where T : BGEntity
        {
            if (sort == null)
            {
                var storeCount = meta.CountEntities;
                var store = meta.RawArray;
                if (filter == null)
                {
                    //do not change to foreach
                    for (var i = 0; i < storeCount; i++) action((T)store[i]);
                }
                else
                {
                    //do not change to foreach
                    for (var i = 0; i < storeCount; i++)
                    {
                        var entity = (T)store[i];
                        if (!filter(entity)) continue;
                        action(entity);
                    }
                }
            }
            else
            {
                var pool = BGListPoolDefault<T>.I;
                var list = pool.Get();
                try
                {
                    var storeCount = meta.CountEntities;
                    var store = meta.RawArray;
                    if (filter == null)
                    {
                        for (var i = 0; i < storeCount; i++) list.Add((T)store[i]);
                    }
                    else
                    {
                        //do not change to foreach
                        for (var i = 0; i < storeCount; i++)
                        {
                            var entity = (T)store[i];
                            if (!filter(entity)) continue;
                            list.Add(entity);
                        }
                    }

                    list.Sort(sort);
                    var count = list.Count;
                    //do not change to foreach
                    for (var i = 0; i < count; i++) action(list[i]);
                }
                finally
                {
                    pool.Return(list);
                }
            }
            /*
             //GC issue
            meta.ForEachEntity(
                entity => action((T)entity),
                filter == null ? null : (Predicate<BGEntity>)(entity => filter((T)entity)),
                sort == null ? null : (Comparison<BGEntity>)((e1, e2) => sort((T)e1, (T)e2)));
        */
        }

        /// <summary>
        /// Find entity for provided table
        /// </summary>
        public static T FindEntity<T>(BGMetaEntity meta, Predicate<T> filter = null) where T : BGEntity
        {
            if (filter == null) return meta.CountEntities == 0 ? null : (T)meta.GetEntity(0);

            var storeCount = meta.CountEntities;
            var items = meta.RawArray;
            for (var i = 0; i < storeCount; i++)
            {
                var entity = (T)items[i];
                if (filter(entity)) return entity;
            }

            return null;
            //GC issue
            // return (T)meta.FindEntity(entity => filter((T)entity));
        }

        /// <summary>
        /// Find entities for provided table
        /// </summary>
        public static List<T> FindEntities<T>(BGMetaEntity meta, Predicate<T> filter, List<T> result, Comparison<T> sort) where T : BGEntity
        {
            if (result == null) result = new List<T>();
            else result.Clear();

            var storeCount = meta.CountEntities;
            if (filter == null)
            {
                for (var i = 0; i < storeCount; i++) result.Add((T)meta.GetEntity(i));
            }
            else
            {
                for (var i = 0; i < storeCount; i++)
                {
                    var entity = (T)meta.GetEntity(i);
                    if (filter(entity)) result.Add(entity);
                }
            }

            if (sort != null) result.Sort(sort);

            /*
            //issue with GC
            ClearReusableEntityList();
            var value = meta.FindEntities(
                filter == null ? (Predicate<BGEntity>)null : e => filter((T)e),
                MultiThreadedEnvironment ? null : reusableList,
                sort == null ? (Comparison<BGEntity>)null : (e1, e2) => sort((T)e1, (T)e2));
            InitList(ref result, value.Count);

            if (value.Count == 0) return result;

            for (var i = 0; i < value.Count; i++) result.Add((T)value[i]);
            ClearReusableEntityList();
            */

            return result;
        }

        /// <summary>
        /// Add an entity to multi-relational field 
        /// </summary>
        public static void MultipleRelationAdd<T>(BGFieldRelationMultipleContract relation, int entityIndex, T related) where T : BGEntity
        {
            if (related == null) throw new Exception("Can not add a related entity because the related entity is null");
            var val = relation[entityIndex];
            if (val == null) val = new List<BGEntity> { related };
            else val.Add(related);
            //this is required for the event to be fired
            relation[entityIndex] = val;
        }

        /// <summary>
        /// Removes an entity from multi-relational field 
        /// </summary>
        public static void MultipleRelationRemove<T>(BGFieldRelationMultipleContract relation, int entityIndex, T related) where T : BGEntity
        {
            if (related == null) throw new Exception("Can not remove a related entity because the value is null");
            var val = relation[entityIndex];
            if (val == null) return;

            val.RemoveAll(e => Equals(e, related));
            //this is required for the event to be fired
            relation[entityIndex] = val.Count == 0 ? null : val;
        }

        /// <summary>
        /// Get a value from multi-relational field 
        /// </summary>
        public static List<T> MultipleRelationGet<T>(BGField<List<BGEntity>> relation, int entityIndex) where T : BGEntity
        {
            var val = relation[entityIndex];
            if (val == null || val.Count == 0) return null;
            var result = new List<T>(val.Count);
            for (var i = 0; i < val.Count; i++) result.Add((T)val[i]);
            return result;
        }

        /// <summary>
        /// Get a value from multi-relational field 
        /// </summary>
        public static List<T> MultipleRelationGet<T>(BGFieldManyRelationsMultiple relation, int entityIndex) where T : BGAbstractEntityI
        {
            var val = relation[entityIndex];
            if (val == null || val.Count == 0) return null;
            var result = new List<T>(val.Count);
            for (var i = 0; i < val.Count; i++) result.Add((T)(object)val[i]);
            return result;
        }


        /// <summary>
        /// Get a value from multi-relational field 
        /// </summary>
        public static List<T> MultipleRelationGet<T>(BGField<List<BGEntity>> relation, int entityIndex, List<T> result) where T : BGAbstractEntityI
        {
            if (result == null) result = new List<T>();
            else result.Clear();
            if (!(relation is BGFieldRelationMultipleI relationMultiple)) throw new Exception("Unsupported relation type " + relation.GetType().FullName);
            return relationMultiple.GetValue(entityIndex, result);
        }

        /// <summary>
        /// Set a value to multi-relational field 
        /// </summary>
        public static void MultipleRelationSet<T>(BGField<List<BGEntity>> relation, int entityIndex, List<T> value) where T : BGEntity
        {
            var val = relation[entityIndex];
            if (value != null && value.Count > 0)
            {
                InitList(ref val, value.Count);
                for (var i = 0; i < value.Count; i++) val.Add(value[i]);
            }
            else val = null;

            relation[entityIndex] = val;
        }

        /// <summary>
        /// Set a value to multi-relational field 
        /// </summary>
        public static void MultipleRelationSet<T>(BGFieldManyRelationsMultiple relation, int entityIndex, List<T> value) where T : BGAbstractEntityI
        {
            var val = relation[entityIndex];
            if (value != null && value.Count > 0)
            {
                InitList(ref val, value.Count);
                for (var i = 0; i < value.Count; i++) val.Add((BGEntity)(object)value[i]);
            }
            else val = null;

            relation[entityIndex] = val;
        }

        /// <summary>
        /// Get a value from multi-relational view relation field 
        /// </summary>
        public static List<T> MultipleViewRelationGet<T>(BGFieldViewRelationMultiple relation, int entityIndex) where T : BGAbstractEntityI
        {
            var val = relation[entityIndex];
            if (val == null || val.Count == 0) return null;
            var result = new List<T>(val.Count);
            for (var i = 0; i < val.Count; i++) result.Add((T)(object)val[i]);
            return result;
        }

        /// <summary>
        /// Set a value to multi-relational view relation  field 
        /// </summary>
        public static void MultipleViewRelationSet<T>(BGFieldViewRelationMultiple relation, int entityIndex, List<T> value) where T : BGAbstractEntityI
        {
            var val = relation[entityIndex];
            if (value != null && value.Count > 0)
            {
                InitList(ref val, value.Count);
                for (var i = 0; i < value.Count; i++) val.Add((BGEntity)(object)value[i]);
            }
            else val = null;

            relation[entityIndex] = val;
        }


        /// <summary>
        /// Get a value from enumList field 
        /// </summary>
        public static List<T> EnumListGet<T>(BGFieldEnumList enumListField, int entityIndex) where T : Enum
        {
            var value = enumListField[entityIndex];
            if (value == null || value.Count == 0) return null;
            var result = new List<T>(value.Count);
            for (var i = 0; i < value.Count; i++) result.Add((T)value[i]);
            return result;
        }

        /// <summary>
        /// Set a value to enumList field 
        /// </summary>
        public static void EnumListSet<T>(BGFieldEnumList fieldEnumList, int entityIndex, List<T> value) where T : Enum
        {
            var valueToSet = fieldEnumList[entityIndex];
            if (value?.Count > 0)
            {
                if (valueToSet == null) valueToSet = new List<Enum>(value.Count);
                else valueToSet.Clear();
                
                for (var i = 0; i < value.Count; i++) valueToSet.Add(value[i]);
            }
            else if (valueToSet?.Count > 0) valueToSet.Clear();

            fieldEnumList[entityIndex] = valueToSet;
        }

        /// <summary>
        /// Get a value from enumList field 
        /// </summary>
        public static List<T> EnumListGet<T>(BGFieldEnumList enumListField, int entityIndex, List<T> result) where T : Enum
        {
            var value = enumListField[entityIndex];
            if (value == null || value.Count == 0)
            {
                result?.Clear();
                return result;
            }

            var count = value.Count;
            if (result == null) result = new List<T>(count);
            else result.Clear();

            for (var i = 0; i < count; i++) result.Add((T)value[i]);
            return result;
        }


        public static List<T> CastList<T>(List<Object> list) where T : Object
        {
            if (list == null || list.Count == 0) return null;
            return list.Cast<T>().ToList();
        }

        //=========================================================================
        //                          Misc private utilities
        //=========================================================================
        //make sure the list is created
        private static void InitList<T>(ref List<T> result, int capacity = 0) where T : BGEntity
        {
            if (result != null) result.Clear();
            else result = new List<T>(capacity);
        }

        //clears reusable list is created
        private static void ClearReusableEntityList()
        {
            if (MultiThreadedEnvironment) return;
            reusableList.Clear();
        }

        private class UnloadEventHelper
        {
            private Action unloadAction;

            public UnloadEventHelper(BGObject target, Action unloadAction)
            {
                this.unloadAction = unloadAction;
                target.OnUnload += Unload;
            }

            private void Unload(BGObject obj)
            {
                obj.OnUnload -= Unload;
                unloadAction?.Invoke();
                unloadAction = null;
            }
        }
    }
}