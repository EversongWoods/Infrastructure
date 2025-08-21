using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "relationMultiple", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerRelationMultiple")]
    public abstract class BGFieldRelationMultipleEB<T, TR> : BGField<List<BGEntity>>,
        BGFieldWithCustomConfigI,
        BGFieldRelationMultipleContract,
        BGFieldReplacementI where T : BGEntity where TR : BGEntity
    {
        protected BGMetaEntityWithEntitiesI<T> MetaTyped;
        public override ushort TypeCode => BGFieldRelationMultiple.CodeType;
        public Type ReplacementForField => typeof(BGFieldRelationMultiple);

        protected readonly BGReverseRelationCache ReverseCache;
        public BGMetaEntity To => Meta.Repo.GetMeta(toId);
        public BGId ToId => toId;
        internal BGId toId;
        public BGMetaEntity RelatedMeta => To;
        public override bool StoredValueIsTheSameAsValueType => false;
        private bool allowDuplicates;

        private BGMetaEntityWithEntitiesI<TR> metaToTyped;
        private readonly BGFieldCodeGenCachedValue<T> dirtyValue;

        /// <summary>
        /// Whether this relation field allows duplicate entities in the value
        /// </summary>
        public bool AllowDuplicates
        {
            get => allowDuplicates;
            set
            {
                if (allowDuplicates == value) return;
                if (!value) BGFieldRelationMultiple.RemoveDuplicates(this);

                allowDuplicates = value;
                ReverseCache.AllowDuplicates = value;
                events.MetaWasChanged(Meta);
            }
        }

        protected bool isReversedListOrderIgnored;

        public bool IsReversedListOrderIgnored
        {
            get => isReversedListOrderIgnored;
            set
            {
                if (isReversedListOrderIgnored == value) return;
                isReversedListOrderIgnored = value;
                ReverseCache.IsOrderIgnored = value;
                events.MetaWasChanged(Meta);
            }
        }

        private BGMetaEntityWithEntitiesI<TR> MetaToTyped
        {
            get
            {
                if (metaToTyped == null) metaToTyped = (BGMetaEntityWithEntitiesI<TR>)Meta.Repo.GetMeta(toId);
                return metaToTyped;
            }
        }

        //for existing
        protected BGFieldRelationMultipleEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base((BGMetaEntity)meta, id, name)
        {
            MetaTyped = meta;
            ReverseCache = new BGReverseRelationCache(this);
            dirtyValue = this as BGFieldCodeGenCachedValue<T>;
        }

        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => null;

        //================================================================================================
        //                                              getters/setters shortcuts
        //================================================================================================
        //used by codegen classes
        public List<TR> GetRelatedEntities(List<BGId> entityIdList, List<TR> result = null)
        {
            if (result == null) result = new List<TR>();
            else result.Clear();

            if (entityIdList == null || entityIdList.Count == 0) return result;

            var toMeta = MetaToTyped;
            //do not change to foreach!
            for (var i = 0; i < entityIdList.Count; i++)
            {
                var entityId = entityIdList[i];
                var entity = toMeta.GetEntityTyped(entityId);
                if (entity != null) result.Add(entity);
            }

            return result;
        }

        //used by codegen classes
        public void SetRelatedEntities(T entity, ref List<BGId> myValue, List<TR> newValue)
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
                        if (myValue == null)
                        {
                            if (newValue?.Count > 0) myValue = new List<BGId>(newValue.Count);
                            else addValues = false;
                        }
                        else
                        {
                            myValue.Clear();
                            if (newValue == null || newValue.Count == 0) addValues = false;
                        }

                        if (addValues)
                        {
                            foreach (var row in allowDuplicates ? newValue : newValue.Distinct())
                            {
                                if (row == null) continue;
                                myValue.Add(row.Id);
                            }
                        }

                        //no further actions are required
                        return;
                }
            }

            if (repoEvents.On)
            {
                if (BGFieldRelationMultiple.AreListsEqual(newValue, myValue)) return;
                reusableList.Clear();
                if (myValue != null) reusableList.AddRange(myValue);
                myValue = SetEntityList(entity, newValue, false, false);
                FireStoredValueChanged(entity, reusableList, myValue);
                reusableList.Clear();
            }
            else SetEntityList(entity, newValue, false, true);
        }

        //used by codegen classes
        public void SetRelatedEntities(T entity, ref List<BGId> myValue, List<TR> newValue, ref bool dirty, List<TR> cachedValue)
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
                        var cachedValueIsNewValue = ReferenceEquals(newValue, cachedValue);
                        if(!cachedValueIsNewValue) cachedValue.Clear();
                        dirty = false;
                        if (myValue == null)
                        {
                            if (newValue?.Count > 0) myValue = new List<BGId>(newValue.Count);
                            else addValues = false;
                        }
                        else
                        {
                            myValue.Clear();
                            if (newValue == null || newValue.Count == 0) addValues = false;
                        }

                        if (addValues)
                        {
                            foreach (var row in allowDuplicates ? newValue : newValue.Distinct())
                            {
                                if (row == null) throw new Exception("One of the entities in the value is null");
                                myValue.Add(row.Id);
                                if(!cachedValueIsNewValue) cachedValue.Add(row);
                            }
                        }

                        //no further actions are required
                        return;
                }
            }

            if (repoEvents.On)
            {
                if (BGFieldRelationMultiple.AreListsEqual(newValue, myValue)) return;
                reusableList.Clear();
                if (myValue != null) reusableList.AddRange(myValue);
                myValue = SetEntityList(entity, newValue, false, false);
                // dirty part (before firing event)
                if (myValue == null)
                {
                    dirty = false;
                    cachedValue.Clear();
                }
                else if (ReferenceEquals(newValue, cachedValue)) dirty = myValue.Count != newValue.Count;
                else
                {
                    if (myValue.Count == newValue.Count)
                    {
                        dirty = false;
                        cachedValue.Clear();
                        cachedValue.AddRange(newValue);
                    }
                    else
                    {
                        dirty = true;
                        cachedValue.Clear();
                    }
                }

                FireStoredValueChanged(entity, reusableList, myValue);
                reusableList.Clear();
            }
            else SetEntityList(entity, newValue, false, true);
        }

        public void Add(T entity, ref List<BGId> values, TR relatedEntity)
        {
            if (relatedEntity == null) throw new Exception("Can not add related entity because the entity is null");
            if (values == null) values = new List<BGId>();
            else if (!allowDuplicates && values.Contains(relatedEntity.Id)) return;
            reusableList.Clear();
            reusableList.AddRange(values);
            ReverseCache.AddRelated(entity, relatedEntity.Id);
            values.Add(relatedEntity.Id);
            FireStoredValueChanged(entity, reusableList, values);
            reusableList.Clear();
        }

        public void Remove(T entity, ref List<BGId> values, TR relatedEntity)
        {
            if (relatedEntity == null) throw new Exception("Can not remove related entity because the entity is null");
            if (values == null) return;
            reusableList.Clear();
            reusableList.AddRange(values);
            var relatedEntityId = relatedEntity.Id;
            ReverseCache.RemoveRelated(entity, relatedEntityId);
            values.RemoveAll(e => e == relatedEntityId);
            FireStoredValueChanged(entity, reusableList, values);
            reusableList.Clear();
        }


        //================================================================================================
        //                                              methods
        //================================================================================================
        public override void OnEntityDelete(BGEntity entity)
        {
            if (ReverseCache.Enabled)
            {
                var related = GetRawStoredValue((T)entity);
                if (related?.Count > 0)
                    //entity Index is not valid at this point- so we need to pass entity.Id
                    for (var i = 0; i < related.Count; i++)
                        ReverseCache.RemoveRelated(entity, related[i]);
            }
        }

        public override void Delete()
        {
            base.Delete();
            MetaTyped = null;
        }

        public override void ClearValue(int entityIndex)
        {
            ReverseRemoveRelated(entityIndex);
            SetStoredValue(entityIndex, null);
        }

        protected void ClearValueNoEvent(int entityIndex)
        {
            var entity = MetaTyped.GetEntityTyped(entityIndex);
            SetRawStoredValue(entity, null, true);
        }

        private void ClearValueNoEventForRelation(int index)
        {
            ReverseRemoveRelated(index);
            ClearValueNoEvent(index);
        }

        /// <inheritdoc/>
        public override BGField CloneTo(BGCloneContextField context)
        {
            var clone = base.CloneTo(context);
            context.OnAfterFieldCreated?.Invoke(clone);
            if (context.copyValues)
                Meta.ForEachEntity(entity => clone.CopyValue(this, entity.Id, entity.Index, entity.Id));

            return clone;
        }

        public override void ForEachValue(Action<int> action)
        {
            var count = Meta.CountEntities;
            for (var i = 0; i < count; i++)
            {
                var storedValue = GetStoredValue(i);
                if (storedValue == null || storedValue.Count == 0) continue;
                action(i);
            }
        }

        public override void CopyValue(BGField fromField, BGId fromEntityId, int fromEntityIndex, BGId toEntityId)
            => CopyValue(new BGCopyCellRequest
            {
                FromField = fromField,
                FromEntityIndex = fromEntityIndex,
                ToEntityIndex = Meta.FindEntityIndex(toEntityId),
            });

        public override void CopyValue(BGCopyCellRequest request)
        {
            request.Copy(this, () =>
            {
                var value = ((BGFieldRelationMultipleContract)request.FromField).GetStoredValue(request.FromEntityIndex);
                ReverseSetRelated(request.ToEntityIndex, value);
                if (value?.Count > 0)
                {
                    var entityTo = MetaTyped.GetEntityTyped(request.ToEntityIndex);
                    var myValue = GetRawStoredValue(entityTo);
                    if (myValue == null) SetRawStoredValue(entityTo, new List<BGId>(value), true);
                    else
                    {
                        myValue.Clear();
                        myValue.AddRange(value);
                    }
                }
                else ClearValueNoEvent(request.ToEntityIndex);
            });
        }

        public override void DuplicateValue(BGId fromEntityId, int fromEntityIndex, BGId toEntityId) =>
            CopyValue(this, fromEntityId, fromEntityIndex, toEntityId);


        public override bool AreStoredValuesEqual(BGField otherField, int myEntityIndex, int otherEntityIndex)
        {
            if (!(otherField is BGFieldContract<List<BGEntity>, List<BGId>> typed)) return false;

            if (myEntityIndex >= Meta.CountEntities) ThrowIndexOutOfBoundOnRead(this, myEntityIndex);
            if (otherEntityIndex >= otherField.Meta.CountEntities) ThrowIndexOutOfBoundOnRead(typed, otherEntityIndex);

            return BGFieldRelationMultiple.AreListsEqual(GetStoredValue(myEntityIndex), typed.GetStoredValue(otherEntityIndex));
        }

        private static readonly List<BGId> reusableList = new List<BGId>();

        public override List<BGEntity> this[int entityIndex]
        {
            get
            {
                var thisEntity = MetaTyped.GetEntityTyped(entityIndex);
                var entityIdList = GetRawStoredValue(thisEntity);
                if (entityIdList == null || entityIdList.Count == 0) return null;

                var result = new List<BGEntity>(entityIdList.Count);
                var toMeta = To;
                //do not change to foreach!
                for (var i = 0; i < entityIdList.Count; i++)
                {
                    var entityId = entityIdList[i];
                    var entity = toMeta[entityId];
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
                    if (BGFieldRelationMultiple.AreListsEqual(value, oldValue)) return;
                    var entity = MetaTyped.GetEntityTyped(entityIndex);
                    var newValue = SetEntityList(entity, value, true, true);
                    FireStoredValueChanged(entity, reusableList, newValue);
                    reusableList.Clear();
                }
                else SetEntityList(MetaTyped.GetEntityTyped(entityIndex), value, true, true);
            }
        }

        public override List<BGEntity> this[BGId entityId]
        {
            get
            {
                //this is slow version with +1 dict lookup to find entity index
                var index = Meta.FindEntityIndex(entityId);
                if (index == -1) throw new BGException("Can not find entity with specified id=$, meta=$, field=$.", entityId, MetaName, Name);
                return this[index];
            }
            set
            {
                //this is slow version with +1 dict lookup to find entity index
                var index = Meta.FindEntityIndex(entityId);
                if (index == -1) throw new BGException("Can not find entity with specified id=$, meta=$, field=$. Setting value is skipped. ", entityId, MetaName, Name);
                this[index] = value;
            }
        }

        /// <inheritdoc />
        public List<BGEntity> GetRelatedEntity(int entityIndex) => this[entityIndex];

        /// <inheritdoc />
        public void SetRelatedEntity(int entityIndex, List<BGEntity> entityList) => this[entityIndex] = entityList;

        public void SetStoredValue(int entityIndex, List<BGId> value)
        {
            ReverseSetRelated(entityIndex, value);
            var entity = MetaTyped.GetEntityTyped(entityIndex);
            if (events.On)
            {
                var oldValue = GetRawStoredValue(entity);
                if (BGFieldRelationMultiple.AreListsEqual(oldValue, value)) return;
                SetRawStoredValue(entity, value, true);
                FireStoredValueChanged(entity, oldValue, value);
            }
            else SetRawStoredValue(entity, value, true);
        }

        public List<BGId> GetStoredValue(int entityIndex) => GetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex));

        public List<BGId>[] CopyRawValues()
        {
            var result = new List<BGId>[Meta.CountEntities];
            for (var i = 0; i < result.Length; i++) result[i] = GetStoredValue(i);
            return result;
        }

        private List<BGId> SetEntityList<TV>(T thisEntity, List<TV> value, bool checkType, bool resetDirty) where TV : BGEntity
        {
            if (value == null || value.Count == 0)
            {
                ReverseRemoveRelated(thisEntity.Index);
                SetRawStoredValue(thisEntity, null, resetDirty);
                return null;
            }

            if (checkType)
            {
                //check entities metas
                var toMeta = RelatedMeta;
                for (var i = 0; i < value.Count; i++)
                {
                    var entity = value[i];
                    if (entity == null) continue;
                    if (entity.Meta.Id != toMeta.Id)
                        throw new BGException("Can not assign related entities: one of the entities has wrong meta! Expected $, actual $", toMeta.Name, entity.Meta.Name);
                }
            }

            var result = GetRawStoredValue(thisEntity);
            if (result == null)
            {
                result = new List<BGId>(value.Count);
                SetRawStoredValue(thisEntity, result, resetDirty);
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

            if (resetDirty) dirtyValue?.SetDirty(thisEntity);

            return result;
        }

        //================================================================================================
        //                                              Reverse cache
        //================================================================================================
        private void ReverseSetRelated(int entityIndex, List<BGId> value)
        {
            if (!ReverseCache.Enabled) return;
            ReverseRemoveRelated(entityIndex);
            if (value == null || value.Count == 0) return;
            var entity = Meta.GetEntity(entityIndex);
            foreach (var id in value) ReverseCache.AddRelated(entity, id);
        }

        public void BuildReverseCache()
        {
            var entities = MetaTyped.RawArrayTyped;
            var count = MetaTyped.CountEntities;
            for (var i = 0; i < count; i++)
            {
                var entity = entities[i];
                var valList = GetRawStoredValue(entity);
                if (valList == null || valList.Count == 0) continue;
                foreach (var val in valList)
                {
                    if (val.IsEmpty) continue;
                    ReverseCache.Ensure(val).Add(entity);
                }
            }
        }

        private void ReverseRemoveRelated(int entityIndex)
        {
            if (!ReverseCache.Enabled) return;
            var related = GetStoredValue(entityIndex);
            if (related == null || related.Count == 0) return;
            var entity = Meta[entityIndex];
            for (var i = 0; i < related.Count; i++) ReverseCache.RemoveRelated(entity, related[i]);
        }

        public List<T> GetValue<T>(int entityIndex, List<T> result) where T : BGAbstractEntityI
        {
            //micro-optimization code copied from base class
            if (entityIndex >= Meta.CountEntities) ThrowIndexOutOfBoundOnRead(this, entityIndex);
            var entityIdList = GetStoredValue(entityIndex);

            if (entityIdList == null || entityIdList.Count == 0) return null;

            if (result == null) result = new List<T>();
            else result.Clear();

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

        //================================================================================================
        //                                              Meaningless
        //================================================================================================
        public override void Swap(int entityIndex1, int entityIndex2)
        {
            //we call it because related entities can be ordered
            if (ReverseCache.Enabled)
            {
                MarkReverseDirty(entityIndex1);
                MarkReverseDirty(entityIndex2);
            }
        }

        private void MarkReverseDirty(int index)
        {
            var related = GetStoredValue(index);
            if (related == null || related.Count == 0) return;
            foreach (var relatedId in related)
            {
                if (relatedId.IsEmpty) continue;
                ReverseCache.MarkDirty(relatedId);
            }
        }

        public override void MoveEntitiesValues(int fromIndex, int toIndex, int numberOfValues)
        {
            //we call it because related entities can be ordered
            ReverseCache.MarkDirty();
        }

        public override void ClearValues() => ReverseCache.Enable(false);

        //================================================================================================
        //                                              Events
        //================================================================================================
        /// <summary>
        /// Fire stored value changed event
        /// </summary>
        public void FireStoredValueChanged(BGEntity entity, List<BGId> oldValue, List<BGId> newValue)
        {
            if (events.ConsumeOnChange(MetaId)) return;
            using (var eventArgs = BGEventArgsFieldWithValue<List<BGEntity>, List<BGId>>.GetInstance(entity, this, oldValue, newValue)) FireValueChanged(eventArgs);

            Meta.FireStoredValueChanged(this, entity, oldValue, newValue, true);
            events.FireAnyChange();
        }

        //================================================================================================
        //                                              relation 
        //================================================================================================
        public List<BGEntity> GetRelatedIn(BGId entityId, List<BGEntity> result = null) => BGFieldRelationMultiple.GetRelatedIn(entityId, ReverseCache, this, result);

        public List<T> GetRelatedInGeneric<T>(BGId entityId, List<T> result = null) where T : BGEntity => BGFieldRelationMultiple.GetRelatedInGeneric(entityId, ReverseCache, result);

        public List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, List<BGEntity> result = null) => BGFieldRelationMultiple.GetRelatedIn(entityIds, ReverseCache, this, result);

        /// <inheritdoc />
        public void ClearToValue(BGId entityId)
        {
            Exception exception = null;
            if (ReverseCache.Enabled) ClearToValueUsingReverseCache(entityId, ref exception);
            else
            {
                var entities = MetaTyped.RawArrayTyped;
                var count = MetaTyped.CountEntities;
                for (var i = 0; i < count; i++)
                {
                    var entity = entities[i];
                    var value = GetRawStoredValue(entity);
                    if (value == null || value.RemoveAll(id1 => id1 == entityId) == 0) continue;

                    dirtyValue?.SetDirty(entity);
                    try
                    {
                        // value value is NOT an error- we can not create new lists just for the event's sake   
                        FireStoredValueChanged(entity, value, value);
                    }
                    catch (Exception e)
                    {
                        if (exception == null) exception = e;
                    }
                }
            }

            if (exception != null) throw exception;
        }

        /// <inheritdoc/>
        public void ClearToValue(HashSet<BGId> entityIds)
        {
            Exception exception = null;
            if (ReverseCache.Enabled)
                foreach (var entityId in entityIds)
                    ClearToValueUsingReverseCache(entityId, ref exception);
            else
            {
                var entities = MetaTyped.RawArrayTyped;
                var count = MetaTyped.CountEntities;
                for (var i = 0; i < count; i++)
                {
                    var entity = entities[i];
                    var value = GetRawStoredValue(entity);
                    if (value == null) continue;

                    if (value.RemoveAll(entityIds.Contains) == 0) continue;

                    dirtyValue?.SetDirty(entity);
                    try
                    {
                        // value value is NOT an error- we can not create new lists just for the event's sake   
                        FireStoredValueChanged(entity, value, value);
                    }
                    catch (Exception e)
                    {
                        if (exception == null) exception = e;
                    }
                }
            }

            if (exception != null) throw exception;
        }

        private void ClearToValueUsingReverseCache(BGId entityId, ref Exception exception)
        {
            var list = ReverseCache.Get(entityId);
            if (list != null)
            {
                foreach (var e in list)
                {
                    var entity = (T)e;
                    var value = GetRawStoredValue(entity);
                    if (value == null || value.RemoveAll(id1 => id1 == entityId) == 0) continue;
                    dirtyValue?.SetDirty(entity);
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
        //                                              serialization
        //================================================================================================
        public override byte[] ToBytes(int entityIndex)
        {
            var result = GetStoredValue(entityIndex);
            if (result == null || result.Count == 0) return null;

            var list = new List<byte>();
            for (var i = 0; i < result.Count; i++)
            {
                var id = result[i];
                list.AddRange(id.ToByteArray());
            }

            return list.ToArray();
        }

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count == 0) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var entity = MetaTyped.GetEntityTyped(entityIndex);
                var result = new List<BGId>(segment.Count / 16);
                for (var i = 0; i < segment.Count; i = i + 16) result.Add(new BGId(segment.Array, segment.Offset + i));

                ReverseSetRelated(entityIndex, result);
                SetRawStoredValue(entity, result, true);
            }
        }

        public void FromBytes(BGBinaryBulkRequestClass request)
        {
            var entities = MetaTyped.RawArrayTyped;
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
                        var entity = entities[entityIndex];
                        var list = GetRawStoredValue(entity);
                        if (list == null) list = new List<BGId>(count);
                        else
                        {
                            list.Clear();
                            if (list.Capacity < count) list.Capacity = count;
                        }

                        SetRawStoredValue(entity, list, true);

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

        public override string ToString(int entityIndex)
        {
            var ids = GetStoredValue(entityIndex);
            if (ids == null || ids.Count == 0) return "";

            var meta = To;
            var builder = new StringBuilder();
            foreach (var id in ids)
            {
                if (builder.Length != 0) builder.Append(A);
                builder.Append(BGFieldRelationMultiple.IdToString(id, meta?[id]));
            }

            var result = builder.ToString();
            builder.Length = 0;
            return result;
        }

        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value)) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var ids = value.Split(AA, StringSplitOptions.RemoveEmptyEntries);
                var result = new List<BGId>(ids.Length);
                foreach (var id in ids) result.Add(BGFieldRelationMultiple.IdFromString(id));

                if (result.Count == 0) ClearValueNoEventForRelation(entityIndex);
                else
                {
                    if (ReverseCache.Enabled) ReverseSetRelated(entityIndex, result);
                    SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), result, true);
                }
            }
        }

        //================================================================================================
        //                                              abstract 
        //================================================================================================
        public abstract void SetRawStoredValue(T entity, List<BGId> value, bool markDirty);
        public abstract List<BGId> GetRawStoredValue(T entity);
    }
}