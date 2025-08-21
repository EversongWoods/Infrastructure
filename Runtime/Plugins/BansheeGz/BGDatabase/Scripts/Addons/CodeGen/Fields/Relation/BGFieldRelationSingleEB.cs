using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "relationSingle", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerRelationSingle")]
    public abstract class BGFieldRelationSingleEB<T, TR> : BGField<BGEntity>,
        BGFieldWithCustomConfigI,
        BGReverseRelationCacheFieldI,
        BGFieldRelationSingleContract, 
        BGFieldReplacementI where T : BGEntity where TR : BGEntity
    {
        protected BGMetaEntityWithEntitiesI<T> MetaTyped;

        //to be used in value getters/setters only 
        private BGMetaEntityWithEntitiesI<TR> metaToTyped;

        public override bool CanBeUsedAsKey => true;
        
        private BGMetaEntityWithEntitiesI<TR> MetaToTyped
        {
            get
            {
                if (metaToTyped == null) metaToTyped = (BGMetaEntityWithEntitiesI<TR>)To;
                return metaToTyped;
            }
        }
        private bool isReversedListOrderIgnored;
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

        public override ushort TypeCode => BGFieldRelationSingle.CodeType;
        public Type ReplacementForField => typeof(BGFieldRelationSingle);

        protected readonly BGReverseRelationCache ReverseCache;
        public BGMetaEntity To => Meta.Repo.GetMeta(toId);
        public BGId ToId => toId;
        internal BGId toId;
        public BGMetaEntity RelatedMeta => To;
        public override bool StoredValueIsTheSameAsValueType => false;

        //for existing
        protected BGFieldRelationSingleEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base((BGMetaEntity)meta, id, name)
        {
            MetaTyped = meta;
            ReverseCache = new BGReverseRelationCache(this);
        }

        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => null;

        //================================================================================================
        //                                              getters/setters shortcuts
        //================================================================================================
        //used by codegen classes
        public TR GetRelatedEntity(BGId relatedEntityId) => relatedEntityId.IsEmpty ? null : MetaToTyped.GetEntityTyped(relatedEntityId);

        //used by codegen classes
        public void SetRelatedEntity(T entity, ref BGId oldValueId, TR newValue)
        {
            var valueId = newValue?.Id ?? BGId.Empty;
            if (oldValueId == valueId) return;
            var repoEvents = events;
            
            //shortcuts
            if (!ReverseCache.Enabled)
            {
                //this is faster setters if no event processing is required & reverse cache is disabled
                switch (GetEventsState(repoEvents))
                {
                    case BGEventsStateEnum.NoEvents:
                        oldValueId =  valueId;
                        return;
                    case BGEventsStateEnum.InBatch:
                        if (oldValueId.Equals(valueId)) return;
                        oldValueId =  valueId;
                        repoEvents.ConsumeOnChange(MetaId);
                        return;
                    case BGEventsStateEnum.AnyChangeOnly:
                        if (oldValueId.Equals(valueId)) return;
                        oldValueId =  valueId;
                        repoEvents.FireAnyChange();
                        return;
                }
            }
            
            ReverseSetRelated(entity.Index, valueId);
            if (repoEvents.On)
            {
                var oldValue = oldValueId.IsEmpty ? null : MetaToTyped.GetEntityTyped(oldValueId);
                FireBeforeValueChanged(entity, oldValue, newValue);
                oldValueId = valueId;
                FireValueChanged(entity, oldValue, newValue);
            }
            else oldValueId = valueId;
        }

        //================================================================================================
        //                                              methods
        //================================================================================================
        public override void OnEntityDelete(BGEntity entity)
        {
            if (ReverseCache.Enabled) ReverseCache.RemoveRelated(entity, GetRawStoredValue((T)entity));
        }

        public override void Delete()
        {
            base.Delete();
            MetaTyped = null;
        }

        public override void ClearValue(int entityIndex)
        {
            ReverseRemoveRelated(entityIndex);
            SetStoredValue(entityIndex, BGId.Empty);
        }

        protected void ClearValueNoEvent(int entityIndex) => SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), BGId.Empty);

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
                if (GetStoredValue(i).IsEmpty) continue;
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
                var value = ((BGFieldRelationSingleContract)request.FromField).GetStoredValue(request.FromEntityIndex);
                ReverseSetRelated(request.ToEntityIndex, value);
                SetRawStoredValue(MetaTyped.GetEntityTyped(request.ToEntityIndex), value);
            });
        }

        public override void DuplicateValue(BGId fromEntityId, int fromEntityIndex, BGId toEntityId) =>
            CopyValue(this, fromEntityId, fromEntityIndex, toEntityId);


        public override bool AreStoredValuesEqual(BGField otherField, int myEntityIndex, int otherEntityIndex)
        {
            if (!(otherField is BGFieldContract<BGEntity, BGId> typed)) return false;

            if (myEntityIndex >= Meta.CountEntities) ThrowIndexOutOfBoundOnRead(this, myEntityIndex);
            if (otherEntityIndex >= otherField.Meta.CountEntities) ThrowIndexOutOfBoundOnRead(typed, otherEntityIndex);

            var myValue = GetStoredValue(myEntityIndex);
            var otherValue = typed.GetStoredValue(otherEntityIndex);
            return myValue == otherValue;
        }

        public override BGEntity this[int entityIndex]
        {
            get
            {
                var entityId = GetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex));
                return entityId.IsEmpty ? null : MetaToTyped.GetEntityTyped(entityId);
            }
            set
            {
                if (value != null && value.Meta.Id != toId) throw new BGException("Can not assign related entity: meta is wrong! Expected $, actual $", RelatedMeta.Name, value.Meta.Name);
                var valueId = value?.Id ?? BGId.Empty;

                ReverseSetRelated(entityIndex, valueId);
                var entity = MetaTyped.GetEntityTyped(entityIndex);
                if (events.On)
                {
                    var oldValue = this[entityIndex];
                    if (Equals(value, oldValue)) return;
                    FireBeforeValueChanged(entity, oldValue, value);
                    SetRawStoredValue(entity, valueId);
                    FireValueChanged(entity, oldValue, value);
                }
                else SetRawStoredValue(entity, valueId);
            }
        }

        public override BGEntity this[BGId entityId]
        {
            get
            {
                //this is slow version with +1 dict lookup to find entity index
                var index = Meta.FindEntityIndex(entityId);
                if (index == -1) throw new BGException("Can not find entity with specified id=$, meta=$, field=$. Default value returned. ", entityId, MetaName, Name);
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
        public BGEntity GetRelatedEntity(int entityIndex) => this[entityIndex];

        /// <inheritdoc />
        public void SetRelatedEntity(int entityIndex, BGEntity entity) => this[entityIndex] = entity;

        public void SetStoredValue(int entityIndex, BGId value)
        {
            ReverseSetRelated(entityIndex, value);
            if (events.On)
            {
                var entity = MetaTyped.GetEntityTyped(entityIndex);
                var oldValue = GetRawStoredValue(entity);
                if (Equals(oldValue, value)) return;
                SetRawStoredValue(entity, value);
                FireStoredValueChanged(entity, oldValue, value);
            }
            else SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), value);
        }

        public BGId GetStoredValue(int entityIndex) => GetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex));

        public BGId[] CopyRawValues()
        {
            var result = new BGId[Meta.CountEntities];
            for (var i = 0; i < result.Length; i++) result[i] = GetStoredValue(i);
            return result;
        }

        //================================================================================================
        //                                              Reverse cache
        //================================================================================================
        private void ReverseSetRelated(int entityIndex, BGId value)
        {
            if (!ReverseCache.Enabled) return;
            var oldValue = GetStoredValue(entityIndex);
            if (value == oldValue) return;

            ReverseCache.RemoveRelated(entityIndex, oldValue);
            ReverseCache.AddRelated(entityIndex, value);
        }

        public void BuildReverseCache()
        {
            var entities = MetaTyped.RawArrayTyped;
            var count = Meta.CountEntities;
            for (var i = 0; i < count; i++)
            {
                var entity = entities[i];
                var id = GetRawStoredValue(entity);
                if (id.IsEmpty) continue;
                ReverseCache.Ensure(id).Add(entity);
            }
        }

        private void ReverseRemoveRelated(int index) => ReverseCache.RemoveRelated(index, GetStoredValue(index));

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
            if (!related.IsEmpty) ReverseCache.MarkDirty(related);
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
        public void FireStoredValueChanged(BGEntity entity, BGId oldValue, BGId newValue)
        {
            if (events.ConsumeOnChange(MetaId)) return;
            using (var eventArgs = BGEventArgsFieldWithValue<BGEntity, BGId>.GetInstance(entity, this, oldValue, newValue)) FireValueChanged(eventArgs);

            Meta.FireStoredValueChanged<BGEntity, BGId>(this, entity, oldValue, newValue, true);
            events.FireAnyChange();
        }

        //================================================================================================
        //                                              relation 
        //================================================================================================
        public List<BGEntity> GetRelatedIn(BGId entityId, List<BGEntity> result = null) => BGFieldRelationSingle.GetRelatedIn(entityId, ReverseCache, this, result);

        public List<T> GetRelatedInGeneric<T>(BGId entityId, List<T> result = null) where T : BGEntity => BGFieldRelationSingle.GetRelatedInGeneric(entityId, ReverseCache, result);

        public List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, List<BGEntity> result = null) => BGFieldRelationSingle.GetRelatedIn(entityIds, ReverseCache, this, result);

        public void ClearToValue(BGId entityId)
        {
            BGFieldRelationSingle.ClearToValue(entityId, ReverseCache, this, entity =>
            {
                SetRawStoredValue((T)entity, BGId.Empty);
                FireStoredValueChanged(entity, entityId, BGId.Empty);
            });
        }

        public void ClearToValue(HashSet<BGId> entityIds)
        {
            Exception exception = null;
            BGFieldRelationSingle.ClearToValue(entityIds, ReverseCache, this, (entity, oldValue) =>
            {
                SetRawStoredValue((T)entity, BGId.Empty);
                try
                {
                    FireStoredValueChanged(entity, oldValue, BGId.Empty);
                }
                catch (Exception ex)
                {
                    if (exception == null) exception = ex;
                }
            });
            if (exception != null) throw exception;
        }

        //================================================================================================
        //                                              Configuration
        //================================================================================================
        /// <inheritdoc />
        public override string ConfigToString() => JsonUtility.ToJson(new JsonConfig { ToId = toId.ToString(), ReverseListOrdered = isReversedListOrderIgnored });

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            var jsonConfig = JsonUtility.FromJson<JsonConfig>(config);
            toId = new BGId(jsonConfig.ToId);
            isReversedListOrderIgnored = jsonConfig.ReverseListOrdered;
            ReverseCache.IsOrderIgnored = isReversedListOrderIgnored;
        }

        [Serializable]
        private struct JsonConfig
        {
            public string ToId;
            public bool ReverseListOrdered;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(24);
            //version
            writer.AddInt(2);
            //toId
            writer.AddId(toId);
            
            //v2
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
                case 2:
                {
                    toId = reader.ReadId();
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
        //                                              serialization
        //================================================================================================
        public override byte[] ToBytes(int entityIndex)
        {
            var relatedId = GetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex));
            return relatedId == BGId.Empty ? null : relatedId.ToByteArray();
        }

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count != 16) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var id1 = new BGId(segment.Array, segment.Offset);
                if (ReverseCache.Enabled) ReverseSetRelated(entityIndex, id1);
                SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), id1);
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
                SetRawStoredValue(entities[cellRequest.EntityIndex], new BGId(array, cellRequest.Offset));
            }
        }

        public override string ToString(int entityIndex)
        {
            var toEntityId = GetStoredValue(entityIndex);
            if (toEntityId == BGId.Empty) return "";
            var meta = To;
            return BGFieldRelationSingle.IdToString(toEntityId, meta?[toEntityId]);
        }

        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value)) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var id1 = BGFieldRelationSingle.IdFromString(value);
                if (ReverseCache.Enabled) ReverseSetRelated(entityIndex, id1);
                SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), id1);
            }
        }

        //================================================================================================
        //                                              abstract 
        //================================================================================================
        public abstract void SetRawStoredValue(T entity, BGId value);
        public abstract BGId GetRawStoredValue(T entity);
    }
}