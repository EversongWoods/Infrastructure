/*
<copyright file="BGFieldRelationMultiple.cs" company="Origine">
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
    /// multiple relation Field 
    /// </summary>
    [FieldDescriptor(Name = "relationMultiple", Folder = "Relation", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerRelationMultiple")]
    public partial class BGFieldRelationMultiple : BGFieldRelationSA<List<BGEntity>, List<BGId>>, BGFieldRelationMultipleContract
    {
        public const ushort CodeType = 45;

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
                if (!value) RemoveDuplicates(this);

                allowDuplicates = value;
                ReverseCache.AllowDuplicates = value;
                events.MetaWasChanged(Meta);
            }
        }

        internal static void RemoveDuplicates(BGFieldRelationMultipleContract field)
        {
            //no duplicates are allowed anymore
            field.Repo.Events.WithEventsDisabled(() =>
            {
                field.Meta.ForEachEntity(entity =>
                {
                    var val = field[entity.Index];
                    if (val == null || val.Count < 2) return;
                    var distinctValues = val.Distinct().ToList();
                    if (val.Count == distinctValues.Count) return;
                    field[entity.Index] = distinctValues;
                });
            });
        }


        //for new
        public BGFieldRelationMultiple(BGMetaEntity meta, string name, BGMetaEntity to) : base(meta, name, to)
        {
        }

        //for existing
        internal BGFieldRelationMultiple(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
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
                if (related != null && related.Count > 0)
                    //entity Index is not valid at this point- so we need to pass entity.Id
                    for (var i = 0; i < related.Count; i++)
                        ReverseCache.RemoveRelated(entity, related[i]);
            }

            base.OnEntityDelete(entity);
        }

        //================================================================================================
        //                                              Configuration
        //================================================================================================
        /// <inheritdoc />
        public override string ConfigToString() => JsonUtility.ToJson(new JsonConfig { ToId = toId.ToString(), AllowDuplicates = allowDuplicates, ReverseListOrdered = isReversedListOrderIgnored });

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            var jsonConfig = JsonUtility.FromJson<JsonConfig>(config);
            toId = new BGId(jsonConfig.ToId);
            allowDuplicates = jsonConfig.AllowDuplicates;
            ReverseCache.AllowDuplicates = allowDuplicates;
            isReversedListOrderIgnored = jsonConfig.ReverseListOrdered;
            ReverseCache.IsOrderIgnored = isReversedListOrderIgnored;
        }

        [Serializable]
        private struct JsonConfig
        {
            public string ToId;
            public bool AllowDuplicates;
            public bool ReverseListOrdered;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(24);
            //version
            writer.AddInt(3);
            //toId
            writer.AddId(toId);

            //version 2
            writer.AddBool(allowDuplicates);

            //version 3
            writer.AddBool(isReversedListOrderIgnored);

            return writer.ToArray();
        }

        /// <inheritdoc />
        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                {
                    toId = reader.ReadId();
                    break;
                }
                case 2:
                case 3:
                {
                    toId = reader.ReadId();
                    allowDuplicates = reader.ReadBool();
                    ReverseCache.AllowDuplicates = allowDuplicates;
                    if (version >= 3)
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
                var value = ((BGFieldRelationMultipleContract)request.FromField).GetStoredValue(request.FromEntityIndex);
                ReverseSetRelated(request.ToEntityIndex, value);
                if (value?.Count > 0)
                {
                    var myValue = StoreGet(request.ToEntityIndex);
                    if (myValue == null) StoreSet(request.ToEntityIndex, new List<BGId>(value));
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
        protected override bool AreStoredValuesEqual(List<BGId> myValue, List<BGId> otherValue) => AreListsEqual(myValue, otherValue);

        internal static bool AreListsEqual(List<BGId> myValue, List<BGId> otherValue)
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
                if (myId != otherId) return false;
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
        private static readonly List<BGId> reusableList = new List<BGId>();

        //use it only in get value method!
        private BGMetaEntity metaToCached;

        /// <inheritdoc />
        public override List<BGEntity> this[int entityIndex]
        {
            get
            {
                //micro-optimization code copied from base class
                if (entityIndex >= StoreCount) ThrowIndexOutOfBoundOnRead(this, entityIndex);
                var entityIdList = StoreItems[entityIndex];

                if (entityIdList == null || entityIdList.Count == 0) return null;

                var result = new List<BGEntity>(entityIdList.Count);
                if (metaToCached == null) metaToCached = To;
                //do not change to foreach!
                for (var i = 0; i < entityIdList.Count; i++)
                {
                    var entityId = entityIdList[i];
                    var entity = metaToCached[entityId];
                    if (entity != null) result.Add(entity);
                }

                return result;
            }
            set
            {
                var repoEvents = events;

                if (!ReverseCache.Enabled)
                {
                    //this is faster setters if no event processing is required & reverse cache is disabled
                    var eventsState = GetEventsState(repoEvents);
                    switch (eventsState)
                    {
                        case BGEventsStateEnum.NoEvents:
                            var addValues = true;
                            var myValue = GetStoredValue(entityIndex);
                            if (myValue == null)
                            {
                                if (value?.Count > 0)
                                {
                                    myValue = new List<BGId>(value.Count);
                                    StoreItems[entityIndex] = myValue;
                                }
                                else addValues = false;
                            }
                            else
                            {
                                myValue.Clear();
                                if (value == null || value.Count == 0) addValues = false;
                            }

                            if (addValues)
                            {
                                foreach (var entity in allowDuplicates ? value : value.Distinct())
                                {
                                    if (entity == null) continue;
                                    if (entity.Meta.Id != toId)
                                        throw new BGException("Can not assign related entities: one of the entities has wrong meta! Expected $, actual $", To.Name, entity.Meta.Name);
                                    myValue.Add(entity.Id);
                                }
                            }
                            //no further actions are required
                            return;
                    }
                }

                if (repoEvents.On)
                {
                    reusableList.Clear();
                    var oldValue = GetStoredValue(entityIndex);
                    if (oldValue != null) reusableList.AddRange(oldValue);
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

        internal static bool AreListsEqual<TV>(List<TV> list1, List<BGId> list2) where TV : BGEntity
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
                if (entity.Id != list2[index2]) return false;
                index2++;
            }

            return index2 == list2.Count;
        }

        public List<T> GetValue<T>(int entityIndex, List<T> result) where T : BGAbstractEntityI
        {
            if (result == null) result = new List<T>();
            else result.Clear();

            //micro-optimization code copied from base class
            if (entityIndex >= StoreCount) ThrowIndexOutOfBoundOnRead(this, entityIndex);
            var entityIdList = StoreItems[entityIndex];

            if (entityIdList == null || entityIdList.Count == 0) return result;

            var relatedMeta = To;
            //do not change to foreach!
            for (var i = 0; i < entityIdList.Count; i++)
            {
                var entityId = entityIdList[i];
                var entity = relatedMeta[entityId];
                if (entity != null) result.Add((T)(object)entity);
            }

            return result;
        }

        /// <inheritdoc />
        public List<BGEntity> GetRelatedEntity(int entityIndex) => this[entityIndex];

        /// <inheritdoc />
        public void SetRelatedEntity(int entityIndex, List<BGEntity> entityList) => this[entityIndex] = entityList;

        private List<BGId> SetEntityList(int entityIndex, List<BGEntity> value)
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
                if (entity.Meta.Id != toId)
                    throw new BGException("Can not assign related entities: one of the entities has wrong meta! Expected $, actual $", To.Name, entity.Meta.Name);
            }

            var thisEntity = Meta[entityIndex];
            var result = StoreGet(entityIndex);
            if (result == null)
            {
                result = new List<BGId>(value.Count);
                StoreSet(entityIndex, result);
            }
            else
            {
                if (ReverseCache.Enabled)
                    foreach (var relatedId in result)
                        ReverseCache.RemoveRelated(thisEntity, relatedId);

                result.Clear();
            }

            var distinctValue = allowDuplicates ? value : value.Distinct();
            foreach (var entity in distinctValue)
            {
                if (entity == null) continue;

                ReverseCache.AddRelated(thisEntity, entity.Id);
                result.Add(entity.Id);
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
                ReverseCache.MarkDirty(relatedId);
            }
        }


        /// <inheritdoc/>
        public override void SetStoredValue(int entityIndex, List<BGId> value)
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
            for (var i = 0; i < related.Count; i++) ReverseCache.RemoveRelated(entity, related[i]);
        }

        private void ReverseSetRelated(int entityIndex, List<BGId> value)
        {
            if (!ReverseCache.Enabled) return;
            ReverseRemoveRelated(entityIndex);
            if (value == null || value.Count == 0) return;
            var entity = Meta.GetEntity(entityIndex);
            foreach (var id in value) ReverseCache.AddRelated(entity, id);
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
                    ReverseCache.Ensure(val).Add(entity);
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
                    if (value == null || value.RemoveAll(id1 => id1 == entityId) == 0) return;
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

                    if (value.RemoveAll(entityIds.Contains) == 0) return;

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

        private void ClearToValueUsingReverseCache(BGId entityId, ref Exception exception)
        {
            var list = ReverseCache.Get(entityId);
            if (list != null)
            {
                foreach (var e in list)
                {
                    var value = StoreGet(e.Index);
                    if (value == null || value.RemoveAll(id1 => id1 == entityId) == 0) continue;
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
        public override List<BGEntity> GetRelatedIn(BGId entityId, List<BGEntity> result = null) => GetRelatedIn(entityId, ReverseCache, this, result);

        internal static List<BGEntity> GetRelatedIn(BGId entityId, BGReverseRelationCache ReverseCache, BGFieldRelationMultipleContract field, List<BGEntity> result)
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

        public override List<T> GetRelatedInGeneric<T>(BGId entityId, List<T> result = null) => GetRelatedInGeneric(entityId, ReverseCache, result);

        internal static List<T> GetRelatedInGeneric<T>(BGId entityId, BGReverseRelationCache ReverseCache, List<T> result) where T : BGEntity
        {
            ReverseCache.Enable(true);
            var list = ReverseCache.Get(entityId);

            if (result == null) result = new List<T>(list?.Count ?? 0);
            else result.Clear();

            if (list != null) BGReverseRelationCache.CopyNoGC(list, result);

            return result;
        }

        /// <inheritdoc/>
        public override List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, List<BGEntity> result = null) => GetRelatedIn(entityIds, ReverseCache, this, result);

        internal static List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, BGReverseRelationCache ReverseCache, BGFieldRelationMultipleContract field, List<BGEntity> result)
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
            var result = StoreItems[entityIndex];
            if (result == null || result.Count == 0) return null;

            var list = new List<byte>();
            for (var i = 0; i < result.Count; i++)
            {
                var id = result[i];
                list.AddRange(id.ToByteArray());
            }

            return list.ToArray();
        }

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count == 0) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var result = new List<BGId>(segment.Count / 16);
                for (var i = 0; i < segment.Count; i = i + 16) result.Add(new BGId(segment.Array, segment.Offset + i));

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
                    const int valueSize = BGFieldId.Size;
                    //remove? too expensive
                    if (cellRequest.Count % valueSize != 0)
                        throw new BGException("Can not convert byte array to value. Wrong byte array size $. Should be dividable by $", cellRequest.Count, valueSize);
                    var count = cellRequest.Count / valueSize;
                    if (count == 0) ClearValueNoEventForRelation(entityIndex);
                    else
                    {
                        var list = StoreItems[entityIndex];
                        if (list == null) list = new List<BGId>(count);
                        else
                        {
                            list.Clear();
                            if (list.Capacity < count) list.Capacity = count;
                        }

                        StoreItems[entityIndex] = list;

                        var upperLimit = offset + valueSize * count;
                        for (var cursor = offset; cursor < upperLimit; cursor += valueSize) list.Add(new BGId(array, cursor));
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

            var meta = To;
            var builder = new StringBuilder();
            foreach (var id in ids)
            {
                if (builder.Length != 0) builder.Append(A);
                builder.Append(IdToString(id, meta?[id]));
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
                var ids = value.Split(AA, StringSplitOptions.RemoveEmptyEntries);
                var result = new List<BGId>();
                foreach (var id in ids) result.Add(IdFromString(id));

                if (result.Count == 0) ClearValueNoEventForRelation(entityIndex);
                else
                {
                    if (ReverseCache.Enabled) ReverseSetRelated(entityIndex, result);
                    StoreSet(entityIndex, result);
                }
            }
        }

        public static string IdToString(BGId entityId, BGEntity entity)
        {
            var toEntityIdString = entityId.ToString();
            var entityName = GetEntityName(entity);
            if (string.IsNullOrEmpty(entityName)) return toEntityIdString;
            return entityName + ValueIdSeparator + toEntityIdString;
        }

        public static string GetEntityName(BGEntity entity)
        {
            var entityName = entity?.Name;
            if (entityName == null) return null;
            return TrimEntityName(entityName);
        }

        public static string TrimEntityName(string entityName)
        {
            entityName = entityName.Trim();
            var separatorIndex = entityName.IndexOf(A);
            if (separatorIndex >= 0) entityName = entityName.Replace("" + A, "");
            if (string.IsNullOrEmpty(entityName)) return null;
            return entityName;
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldRelationMultiple(meta, id, name);
    }
}