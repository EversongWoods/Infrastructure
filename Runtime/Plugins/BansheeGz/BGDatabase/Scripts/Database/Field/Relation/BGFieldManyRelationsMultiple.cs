/*
<copyright file="BGFieldManyRelationsMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// many tables multiple relation Field 
    /// </summary>
    [FieldDescriptor(Name = "manyTablesRelationMultiple", Folder = "Relation", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerManyRelationsMultiple")]
    public class BGFieldManyRelationsMultiple : BGFieldRelationMA<List<BGEntity>, List<BGRowRef>>, BGFieldManyRelationsMultipleContract
    {
        public const ushort CodeType = 42;

        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;

        private bool allowDuplicates;

        /// <summary>
        /// Whether this relation field allows duplicate entities in the value
        /// </summary>
        public bool AllowDuplicates
        {
            get => allowDuplicates;
            set
            {
                if (allowDuplicates == value) return;
                if (!value)
                    //no duplicates are allowed anymore
                    Meta.Repo.Events.WithEventsDisabled(() =>
                    {
                        Meta.ForEachEntity(entity =>
                        {
                            var val = this[entity.Index];
                            if (val == null || val.Count < 2) return;
                            var distinctValues = val.Distinct().ToList();
                            if (val.Count == distinctValues.Count) return;
                            this[entity.Index] = distinctValues;
                        });
                    });

                allowDuplicates = value;
                ReverseCache.AllowDuplicates = value;
                events.MetaWasChanged(Meta);
            }
        }

        //for new
        public BGFieldManyRelationsMultiple(BGMetaEntity meta, string name, List<BGMetaEntity> to) : base(meta, name, to)
        {
        }

        //for existing
        internal BGFieldManyRelationsMultiple(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Callbacks
        //================================================================================================
        /// <inheritdoc/>
        public override void OnEntityDelete(BGEntity entity)
        {
            if (ReverseCache.Enabled)
            {
                var related = StoreGet(entity.Index);
                if (related?.Count > 0)
                    //entity Index is not valid at this point- so we need to pass entity.Id
                    for (var i = 0; i < related.Count; i++)
                        ReverseCache.RemoveRelated(entity, related[i].EntityId);
            }

            base.OnEntityDelete(entity);
        }

        /// <inheritdoc/>
        protected override void OnRemoveRelatedMeta(BGMetaEntity metaEntity)
        {
            Meta.ForEachEntity(entity =>
            {
                var related = this[entity.Index];
                if (related == null || related.Count == 0) return;
                for (var i = related.Count - 1; i >= 0; i--)
                {
                    var relatedEntity = related[i];
                    if (relatedEntity.MetaId == metaEntity.Id) related.RemoveAt(i);
                }

                this[entity.Index] = related;
            });
        }

        //================================================================================================
        //                                              Configuration
        //================================================================================================
        /// <inheritdoc />
        public override string ConfigToString()
        {
            var metas = RelatedMetas;
            var jsonConfig = new JsonConfig { ToIds = new List<string>(metas.Count), AllowDuplicates = allowDuplicates, ReverseListOrdered = isReversedListOrderIgnored };
            foreach (var meta in metas) jsonConfig.ToIds.Add(meta.Id.ToString());
            return JsonUtility.ToJson(jsonConfig);
        }

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            ToIds.Clear();
            if (string.IsNullOrEmpty(config)) return;
            var fromJson = JsonUtility.FromJson<JsonConfig>(config);
            allowDuplicates = fromJson.AllowDuplicates;
            ReverseCache.AllowDuplicates = allowDuplicates;
            isReversedListOrderIgnored = fromJson.ReverseListOrdered;
            ReverseCache.IsOrderIgnored = isReversedListOrderIgnored;

            if (fromJson.ToIds != null)
                foreach (var jsonToId in fromJson.ToIds)
                {
                    if (!BGId.TryParse(jsonToId, out var id)) continue;
                    ToIds.Add(id);
                }
        }

        [Serializable]
        private struct JsonConfig
        {
            public List<string> ToIds;
            public bool AllowDuplicates;
            public bool ReverseListOrdered;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(32);
            //version
            writer.AddInt(2);

            //duplicates
            writer.AddBool(allowDuplicates);

            //toId
            var relatedMetas = RelatedMetas;
            writer.AddArray(() =>
            {
                foreach (var relatedMeta in relatedMetas) writer.AddId(relatedMeta.Id);
            }, relatedMetas.Count);

            //v2
            writer.AddBool(isReversedListOrderIgnored);

            return writer.ToArray();
        }

        /// <inheritdoc />
        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
            ToIds.Clear();
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                case 2:
                {
                    allowDuplicates = reader.ReadBool();
                    ReverseCache.AllowDuplicates = allowDuplicates;
                    reader.ReadArray(() => ToIds.Add(reader.ReadId()));

                    if (version >= 2)
                    {
                        isReversedListOrderIgnored = reader.ReadBool();
                        ReverseCache.IsOrderIgnored = isReversedListOrderIgnored;
                    }

                    break;
                }
                default:
                {
                    throw new BGException("Unknown version: $", version);
                }
            }
        }

        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc />
        public override void CopyValue(BGCopyCellRequest request)
        {
            request.Copy(this, () =>
            {
                var value = ((BGFieldManyRelationsMultiple)request.FromField).StoreGet(request.FromEntityIndex);
                ReverseSetRelated(request.ToEntityIndex, value);
                if (value?.Count > 0)
                {
                    var myValue = StoreGet(request.ToEntityIndex);
                    if (myValue == null) StoreSet(request.ToEntityIndex, new List<BGRowRef>(value));
                    else
                    {
                        myValue.Clear();
                        myValue.AddRange(value);
                    }
                }
                else ClearValueNoEvent(request.ToEntityIndex);
            });
        }

        /// <inheritdoc/>
        protected override bool AreStoredValuesEqual(List<BGRowRef> myValue, List<BGRowRef> otherValue)
        {
            var myEmpty = myValue == null || myValue.Count == 0;
            var otherEmpty = otherValue == null || otherValue.Count == 0;
            if (myEmpty && otherEmpty) return true;
            if (myEmpty || otherEmpty) return false;
            if (myValue.Count != otherValue.Count) return false;
            for (var i = 0; i < myValue.Count; i++)
            {
                var myId = myValue[i];
                var otherId = otherValue[i];
                if (!myId.Equals(otherId)) return false;
            }

            return true;
        }

/*
        /// <inheritdoc />
        public override bool ClearValue(BGId entityId)
        {
//            from2ToList.Remove(entityId);
            return base.ClearValue(entityId);
        }
*/

        private static readonly List<BGRowRef> reusableList = new List<BGRowRef>();

        /// <inheritdoc />
        public override List<BGEntity> this[int entityIndex]
        {
            get
            {
                //micro-optimization code copied from base class
                if (entityIndex >= StoreCount) ThrowIndexOutOfBoundOnRead(this, entityIndex);
                var entityIdList = StoreItems[entityIndex];
                if (entityIdList == null || entityIdList.Count == 0) return null;

                var result = new List<BGEntity>();

                //do not change to foreach!
                for (var i = 0; i < entityIdList.Count; i++)
                {
                    var rowRef = entityIdList[i];
                    var entity = rowRef.GetEntity(Repo);
                    if (entity != null) result.Add(entity);
                }

                return result;
            }
            set
            {
                if (events.On)
                {
                    reusableList.Clear();
                    var oldValue = GetStoredValue(entityIndex);
                    if (oldValue != null) reusableList.AddRange(oldValue);
                    //too slow
                    if (AreListsEqual(value, oldValue)) return;
                    var entity = Meta[entityIndex];
                    // FireBeforeValueChanged(entity, oldValue, value);
                    var newValue = SetEntityList(entityIndex, value);
                    // FireValueChanged(entity, oldValue, value);
                    FireStoredValueChanged(entity, reusableList, newValue);
                    reusableList.Clear();
                }
                else SetEntityList(entityIndex, value);
            }
        }

        internal static bool AreListsEqual<TV>(List<TV> list1, List<BGRowRef> list2) where TV : BGEntity
        {
            var list1Empty = list1 == null || list1.Count == 0;
            var list2Empty = list2 == null || list2.Count == 0;
            if (list1Empty && list2Empty) return true;
            if (list1Empty || list2Empty) return false;
            var index2 = 0;
            for (var i = 0; i < list1.Count; i++)
            {
                var entity = list1[i];
                if (entity == null) continue;
                if (index2 >= list2.Count) return false;
                if (entity.Id != list2[index2].EntityId) return false;
                index2++;
            }

            return index2 == list2.Count;
        }


        public List<T> GetValue<T>(int entityIndex, List<T> result) where T : BGAbstractEntityI
        {
            //micro-optimization code copied from base class
            if (entityIndex >= StoreCount) ThrowIndexOutOfBoundOnRead(this, entityIndex);
            var entityIdList = StoreItems[entityIndex];
            if (entityIdList == null || entityIdList.Count == 0) return null;

            if (result == null) result = new List<T>();
            else result.Clear();

            //do not change to foreach!
            for (var i = 0; i < entityIdList.Count; i++)
            {
                var rowRef = entityIdList[i];
                var entity = rowRef.GetEntity(Repo);
                if (entity != null) result.Add((T)(object)entity);
            }

            return result;
        }

        /// <inheritdoc />
        public List<BGEntity> GetRelatedEntity(int entityIndex) => this[entityIndex];

        /// <inheritdoc />
        public void SetRelatedEntity(int entityIndex, List<BGEntity> entityList) => this[entityIndex] = entityList;

        private List<BGRowRef> SetEntityList(int entityIndex, List<BGEntity> value)
        {
            if (value == null || value.Count == 0)
            {
                ClearValueNoEventForRelation(entityIndex);
                return null;
            }

            //check entities metas
            for (var i = 0; i < value.Count; i++)
            {
                var entity = value[i];
                if (entity == null) continue;
                CheckMetaId(entity);
            }

            var thisEntity = Meta[entityIndex];
            var result = StoreGet(entityIndex);
            if (result == null)
            {
                result = new List<BGRowRef>(value.Count);
                StoreSet(entityIndex, result);
            }
            else
            {
                if (ReverseCache.Enabled)
                    foreach (var relatedId in result)
                        ReverseCache.RemoveRelated(thisEntity, relatedId.EntityId);

                result.Clear();
            }

            var distinctValue = allowDuplicates ? value : value.Distinct();
            foreach (var entity in distinctValue)
            {
                if (entity == null) continue;

                ReverseCache.AddRelated(thisEntity, entity.Id);
                result.Add(new BGRowRef(entity));
            }

            return result;
        }

        /// <inheritdoc/>
        public override void ClearValue(int entityIndex)
        {
            ReverseRemoveRelated(entityIndex);
            base.ClearValue(entityIndex);
        }

        private void ClearValueNoEventForRelation(int index)
        {
            ReverseRemoveRelated(index);
            ClearValueNoEvent(index);
        }

        /// <inheritdoc/>
        public override void Swap(int entityIndex1, int entityIndex2)
        {
            //we call it because related entities can be ordered
            if (ReverseCache.Enabled)
            {
                MarkReverseDirty(entityIndex1);
                MarkReverseDirty(entityIndex2);
            }

            base.Swap(entityIndex1, entityIndex2);
        }

        private void MarkReverseDirty(int index)
        {
            var related = StoreGet(index);
            if (related == null || related.Count == 0) return;
            foreach (var relatedId in related)
            {
                if (relatedId.IsEmpty) continue;
                ReverseCache.MarkDirty(relatedId.EntityId);
            }
        }


        /// <inheritdoc/>
        public override void SetStoredValue(int entityIndex, List<BGRowRef> value)
        {
            ReverseSetRelated(entityIndex, value);
            base.SetStoredValue(entityIndex, value);
        }

        //================================================================================================
        //                                              Reverse Relation cache
        //================================================================================================
        private void ReverseRemoveRelated(int entityIndex)
        {
            if (!ReverseCache.Enabled) return;

            var related = StoreGet(entityIndex);
            if (related == null || related.Count == 0) return;
            var entity = Meta[entityIndex];
            for (var i = 0; i < related.Count; i++) ReverseCache.RemoveRelated(entity, related[i].EntityId);
        }

        private void ReverseSetRelated(int entityIndex, List<BGRowRef> value)
        {
            if (!ReverseCache.Enabled) return;

            ReverseRemoveRelated(entityIndex);

            if (value == null || value.Count == 0) return;
            var entity = Meta.GetEntity(entityIndex);
            foreach (var tuple in value) ReverseCache.AddRelated(entity, tuple.EntityId);
        }

        /// <inheritdoc/>
        public override void BuildReverseCache()
        {
            StoreForEachKeyValue((index, valList) =>
            {
                if (valList == null || valList.Count == 0) return;
                var entity = Meta[index];
                foreach (var val in valList)
                {
                    if (val.IsEmpty) continue;
                    var value = ReverseCache.Ensure(val.EntityId);
                    value.Add(entity);
                }
            });
        }

        //================================================================================================
        //                                              Relation
        //================================================================================================
        /// <inheritdoc />
        public override void ClearToValue(BGId entityId)
        {
            Exception exception = null;
            if (ReverseCache.Enabled) ClearToValueUsingReverseCache(entityId, ref exception);
            else
                StoreForEachKeyValue((index, value) =>
                {
                    if (value == null || value.RemoveAll(rowRef => rowRef.EntityId == entityId) == 0) return;
                    try
                    {
                        // value value is NOT an error- we can not create new lists just for the event's sake   
                        FireStoredValueChanged(Meta[index], value, value);
                    }
                    catch (Exception e)
                    {
                        if (exception == null) exception = e;
                    }
                });

            if (exception != null) throw exception;
        }

        /// <inheritdoc/>
        public override void ClearToValue(HashSet<BGId> entityIds)
        {
            Exception exception = null;
            if (ReverseCache.Enabled)
                foreach (var entityId in entityIds)
                    ClearToValueUsingReverseCache(entityId, ref exception);
            else
                StoreForEachKeyValue((index, value) =>
                {
                    if (value == null) return;

                    if (value.RemoveAll(tuple => entityIds.Contains(tuple.EntityId)) == 0) return;

                    try
                    {
                        // value value is NOT an error- we can not create new lists just for the event's sake   
                        FireStoredValueChanged(Meta[index], value, value);
                    }
                    catch (Exception e)
                    {
                        if (exception != null) exception = e;
                    }
                });

            if (exception != null) throw exception;
        }

        private void ClearToValueUsingReverseCache(BGId entityId, ref Exception exception)
        {
            var list = ReverseCache.Get(entityId);
            if (list != null)
            {
                foreach (var e in list)
                {
                    var value = StoreGet(e.Index);
                    if (value == null || value.RemoveAll(tuple => tuple.EntityId == entityId) == 0) continue;
                    try
                    {
                        // value value is NOT an error- we can not create new lists just for the event's sake   
                        FireStoredValueChanged(e, value, value);
                    }
                    catch (Exception ex)
                    {
                        if (exception == null) exception = ex;
                    }
                }

                ReverseCache.Remove(entityId);
            }
        }

        /// <inheritdoc />
        public override List<BGEntity> GetRelatedIn(BGId entityId, List<BGEntity> result = null)
        {
            ReverseCache.Enable(true);
            var list = ReverseCache.Get(entityId);
            if (result != null)
            {
                result.Clear();
                if (list != null) BGReverseRelationCache.CopyNoGC(list, result);
            }
            else if (list == null) result = new List<BGEntity>();
            else result = new List<BGEntity>(list);

            return result;
        }

        public override List<T> GetRelatedInGeneric<T>(BGId entityId, List<T> result = null)
        {
            ReverseCache.Enable(true);
            var list = ReverseCache.Get(entityId);

            if (result == null) result = new List<T>(list?.Count ?? 0);
            else result.Clear();

            if (list != null) BGReverseRelationCache.CopyNoGC(list, result);
            return result;
        }

        /// <inheritdoc/>
        public override List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, List<BGEntity> result = null)
        {
            if (entityIds == null || entityIds.Count == 0)
            {
                result?.Clear();
                return result;
            }

            ReverseCache.Enable(true);
            var set = new HashSet<BGEntity>();
            foreach (var entityId in entityIds)
            {
                var list = ReverseCache.Get(entityId);
                if (list == null) continue;

                foreach (var entity in list) set.Add(entity);
            }

            if (result == null) result = new List<BGEntity>(set);
            else result.AddRange(set);
            return result;
        }

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex)
        {
            var list = StoreItems[entityIndex];
            if (list == null || list.Count == 0) return null;

            var result = new byte[list.Count * 32];
            for (var i = 0; i < list.Count; i++)
            {
                var tuple = list[i];
                var start = i * 32;
                tuple.MetaId.ToByteArray(result, start);
                tuple.EntityId.ToByteArray(result, start + 16);
            }

            return result;
        }

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count == 0) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var result = new List<BGRowRef>(segment.Count / 32);
                for (var i = 0; i < segment.Count; i += 32)
                {
                    var startIndex = segment.Offset + i;
                    var metaId = new BGId(segment.Array, startIndex);
                    var entityId = new BGId(segment.Array, startIndex + 16);
                    result.Add(new BGRowRef(metaId, entityId));
                }

                ReverseSetRelated(entityIndex, result);
                StoreItems[entityIndex] = result;
            }
        }

        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestClass request)
        {
            var array = request.Array;
            var requests = request.CellRequests;
            var length = requests.Length;
            for (var i = 0; i < length; i++)
            {
                var cellRequest = requests[i];
                var entityIndex = cellRequest.EntityIndex;
                var offset = cellRequest.Offset;
                try
                {
                    const int valueSize = BGFieldId.Size * 2;
                    //remove? too expensive
                    if (cellRequest.Count % valueSize != 0)
                        throw new BGException("Can not convert byte array to value. Wrong byte array size $. Should be dividable by $", cellRequest.Count, valueSize);
                    var count = cellRequest.Count / valueSize;
                    if (count == 0) StoreItems[entityIndex] = default;
                    else
                    {
                        var list = StoreItems[entityIndex];
                        if (list == null) list = new List<BGRowRef>(count);
                        else
                        {
                            list.Clear();
                            if (list.Capacity < count) list.Capacity = count;
                        }

                        StoreItems[entityIndex] = list;

                        var upperLimit = offset + valueSize * count;
                        for (var cursor = offset; cursor < upperLimit; cursor += valueSize)
                        {
                            var metaId = new BGId(array, cursor);
                            var entityId = new BGId(array, cursor + BGFieldId.Size);
                            list.Add(new BGRowRef(metaId, entityId));
                        }
                    }
                }
                catch (Exception e)
                {
                    request.OnError?.Invoke(e);
                }
            }
        }

        /// <inheritdoc />
        public override string ToString(int entityIndex)
        {
            var ids = StoreItems[entityIndex];
            if (ids == null || ids.Count == 0) return "";

            var builder = new StringBuilder();
            foreach (var rowRef in ids)
            {
                if (rowRef.IsEmpty) continue;
                if (builder.Length != 0) builder.Append(A);
                builder.Append(RowRefToString(rowRef, Repo).Replace("" + A, ""));
            }

            var result = builder.ToString();
            builder.Length = 0;
            return result;
        }

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value)) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var allRelated = value.Split(AA, StringSplitOptions.RemoveEmptyEntries);
                var result = new List<BGRowRef>();
                foreach (var related in allRelated)
                {
                    var rowRef = StringToRowRef(related);
                    if (!rowRef.IsEmpty) result.Add(rowRef);
                }

                if (result.Count == 0) ClearValueNoEventForRelation(entityIndex);
                else
                {
                    ReverseSetRelated(entityIndex, result);
                    StoreSet(entityIndex, result);
                }
            }
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldManyRelationsMultiple(meta, id, name);
    }
}