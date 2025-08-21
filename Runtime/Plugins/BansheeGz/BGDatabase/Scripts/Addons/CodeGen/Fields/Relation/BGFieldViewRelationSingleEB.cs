using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "viewRelationSingle", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerViewRelationSingle")]
    public abstract class BGFieldViewRelationSingleEB<T, TR> : BGField<BGEntity>,
        BGFieldWithCustomConfigI,
        BGReverseRelationCacheFieldI,
        BGFieldViewRelationSingleContract, 
        BGFieldReplacementI where T : BGEntity where TR : BGAbstractEntityI
    {
        public override ushort TypeCode => BGFieldViewRelationSingle.CodeType;
        public Type ReplacementForField => typeof(BGFieldViewRelationSingle);

        private BGMetaView view;
        private BGId viewId;
        protected readonly BGReverseRelationCache ReverseCache;
        protected BGMetaEntityWithEntitiesI<T> MetaTyped;

        /// <inheritdoc/>
        public override bool StoredValueIsTheSameAsValueType => false;

        /// <summary>
        /// Related view
        /// </summary>
        public BGMetaView View
        {
            get
            {
                if (view != null) return view;
                view = Repo.GetView(viewId);
                return view;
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
        public BGId ViewId => viewId;

        //for existing
        protected BGFieldViewRelationSingleEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base((BGMetaEntity)meta, id, name)
        {
            MetaTyped = meta;
            ReverseCache = new BGReverseRelationCache(this);
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => null;

        //================================================================================================
        //                                              Overrides
        //================================================================================================
        /// <inheritdoc/>
        public List<BGMetaEntity> RelatedMetas => View.Metas;

        public List<BGId> ToIds => new List<BGId>(View.Mappings.IncludedMetas);

        /// <inheritdoc/>
        public void RemoveRelatedMeta(BGMetaEntity metaEntity) => OnRemoveRelatedMeta(metaEntity);

        /// <inheritdoc/>
        public void AddRelatedMeta(BGMetaEntity metaEntity)
        {
        }

        protected void CheckMetaId(BGEntity entity)
        {
            if (!View.Mappings.IsIncluded(entity.MetaId))
                throw new BGException("Can not assign entity [$] as related entity for field [$]: meta [$] is not included in view [$]!",
                    entity.FullName, FullName, entity.MetaName, View.Name);
        }

        //================================================================================================
        //                                              Configuration
        //================================================================================================
        /// <inheritdoc />
        public override string ConfigToString() => JsonUtility.ToJson(new JsonConfig { ViewId = viewId.ToString(), ReverseListOrdered =isReversedListOrderIgnored});

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            if (string.IsNullOrEmpty(config)) return;
            var fromJson = JsonUtility.FromJson<JsonConfig>(config);
            view = null;
            BGId.TryParse(fromJson.ViewId, out viewId);
            isReversedListOrderIgnored = fromJson.ReverseListOrdered;
            ReverseCache.IsOrderIgnored = isReversedListOrderIgnored;
        }

        [Serializable]
        private struct JsonConfig
        {
            public string ViewId;
            public bool ReverseListOrdered;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(21);
            //version
            writer.AddInt(2);
            //view Id
            writer.AddId(viewId);
            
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
                    view = null;
                    viewId = reader.ReadId();

                    if (version >= 2)
                    {
                        isReversedListOrderIgnored = reader.ReadBool();
                        ReverseCache.IsOrderIgnored = isReversedListOrderIgnored;
                    }
                    
                    break;
                }
                default:
                    throw new BGException("Unknown version: $", version);
            }
        }

        //================================================================================================
        //                                              BGFieldManyRelationsSingle
        //================================================================================================
        public override void OnEntityDelete(BGEntity entity)
        {
            //do not use index as argument to ReverseCache because it's not valid at this point
            if (ReverseCache.Enabled)
            {
                var rowRef = GetRawStoredValue((T)entity);
                if (!rowRef.IsEmpty) ReverseCache.RemoveRelated(entity, rowRef.EntityId);
            }

            base.OnEntityDelete(entity);
        }

        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc />
        public override BGEntity this[int entityIndex]
        {
            get
            {
                var rowRef = GetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex));
                return rowRef.IsEmpty ? null : rowRef.GetEntity(Repo);
            }
            set
            {
                if (value == null)
                {
                    ClearValue(entityIndex);
                    ReverseRemoveRelated(entityIndex);
                }
                else
                {
                    CheckMetaId(value);

                    var rowRef = new BGRowRef(value);
                    ReverseSetRelated(entityIndex, rowRef);
                    if (events.On)
                    {
                        var oldValue = this[entityIndex];
                        if (Equals(value, oldValue)) return;
                        var entity = MetaTyped.GetEntityTyped(entityIndex);
                        FireBeforeValueChanged(entity, oldValue, value);
                        SetRawStoredValue(entity, rowRef);
                        FireValueChanged(entity, oldValue, value);
                    }
                    else SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), rowRef);
                }
            }
        }

        /// <inheritdoc />
        public override BGEntity this[BGId entityId]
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
                if (index == -1) throw new BGException("Can not find entity with specified id=$, meta=$, field=$.", entityId, MetaName, Name);
                this[index] = value;
            }
        }

        /// <inheritdoc />
        public BGEntity GetRelatedEntity(int entityIndex) => this[entityIndex];

        /// <inheritdoc />
        public void SetRelatedEntity(int entityIndex, BGEntity entity) => this[entityIndex] = entity;

        private void ClearValueNoEventForRelation(int index)
        {
            ReverseRemoveRelated(index);
            ClearValueNoEvent(index);
        }

        /// <inheritdoc/>
        public void SetStoredValue(int entityIndex, BGRowRef value)
        {
            ReverseSetRelated(entityIndex, value);
            var entity = MetaTyped.GetEntityTyped(entityIndex);
            if (events.On)
            {
                var oldValue = GetRawStoredValue(entity);
                if (Equals(oldValue, value)) return;
                SetRawStoredValue(entity, value);
                FireStoredValueChanged(Meta[entityIndex], oldValue, value);
            }
            else SetRawStoredValue(entity, value);
        }

        /// <inheritdoc />
        public override void CopyValue(BGCopyCellRequest request)
        {
            request.Copy(this, () =>
            {
                var value = ((BGFieldManyRelationsSingleContract)request.FromField).GetStoredValue(request.FromEntityIndex);
                ReverseSetRelated(request.ToEntityIndex, value);
                SetRawStoredValue(MetaTyped.GetEntityTyped(request.ToEntityIndex), value);
            });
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
        }

        private void MarkReverseDirty(int index)
        {
            var related = GetStoredValue(index);
            if (!related.IsEmpty) ReverseCache.MarkDirty(related.EntityId);
        }
        
        //================================================================================================
        //                                              Reverse cache
        //================================================================================================
        /// <inheritdoc/>
        public void BuildReverseCache()
        {
            var entities = MetaTyped.RawArrayTyped;
            var count = Meta.CountEntities;
            for (var i = 0; i < count; i++)
            {
                var entity = entities[i];
                var val = GetRawStoredValue(entity);
                if (val.IsEmpty) continue;
                ReverseCache.Ensure(val.EntityId).Add(entity);
            }
        }

        private void ReverseSetRelated(int entityIndex, BGRowRef value)
        {
            if (!ReverseCache.Enabled) return;
            var oldValue = GetStoredValue(entityIndex);
            if (Equals(value, oldValue)) return;

            if (!oldValue.IsEmpty) ReverseCache.RemoveRelated(entityIndex, oldValue.EntityId);
            if (!value.IsEmpty) ReverseCache.AddRelated(entityIndex, value.EntityId);
        }

        private void ReverseRemoveRelated(int index)
        {
            if (!ReverseCache.Enabled) return;
            var tuple = GetStoredValue(index);
            if (!tuple.IsEmpty) ReverseCache.RemoveRelated(index, tuple.EntityId);
        }

        //================================================================================================
        //                                              Relation BGFieldRelationMA
        //================================================================================================
        /// <inheritdoc />
        public void ClearToValue(BGId id)
        {
            BGFieldManyRelationsSingle.ClearToValue(id, ReverseCache, this, (entity, oldValue) =>
            {
                SetRawStoredValue((T)entity, BGRowRef.Empty);
                FireStoredValueChanged(entity, oldValue, BGRowRef.Empty);
            });
        }

        /// <inheritdoc />
        public void ClearToValue(HashSet<BGId> entityIds)
        {
            Exception exception = null;
            BGFieldManyRelationsSingle.ClearToValue(entityIds, ReverseCache, this, (entity, oldValue) =>
            {
                SetRawStoredValue((T)entity, BGRowRef.Empty);
                try
                {
                    FireStoredValueChanged(entity, oldValue, BGRowRef.Empty);
                }
                catch (Exception ex)
                {
                    if (exception == null) exception = ex;
                }
            });
            if (exception != null) throw exception;
        }

        /// <inheritdoc />
        public List<BGEntity> GetRelatedIn(BGId entityId, List<BGEntity> result = null) => BGFieldManyRelationsSingle.GetRelatedIn(entityId, ReverseCache, result);

        public List<TE> GetRelatedInGeneric<TE>(BGId entityId, List<TE> result = null) where TE : BGEntity => BGFieldManyRelationsSingle.GetRelatedInGeneric(entityId, ReverseCache, result);

        /// <inheritdoc/>
        public List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, List<BGEntity> result = null) => BGFieldManyRelationsSingle.GetRelatedIn(entityIds, ReverseCache, result);

        /// <inheritdoc/>
        protected void OnRemoveRelatedMeta(BGMetaEntity metaEntity)
        {
            Meta.ForEachEntity(entity =>
            {
                var related = this[entity.Index];
                if (related == null || related.MetaId != metaEntity.Id) return;
                this[entity.Index] = null;
            });
        }

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex)
        {
            var rowRef = GetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex));
            return rowRef.IsEmpty ? null : rowRef.ToBytes();
        }

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count != 32) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var rowRef = new BGRowRef(segment);
                ReverseSetRelated(entityIndex, rowRef);
                SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), rowRef);
            }
        }

        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestClass request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var requests = request.CellRequests;
            var length = requests.Length;
            for (var i = 0; i < length; i++)
            {
                var cellRequest = requests[i];
                if (cellRequest.Count != 32) ClearValueNoEventForRelation(cellRequest.EntityIndex);
                else SetRawStoredValue(entities[cellRequest.EntityIndex], new BGRowRef(array, cellRequest.Offset));
            }
        }

        /// <inheritdoc />
        public override string ToString(int entityIndex) => BGFieldViewRelationSingle.RowRefToString(GetStoredValue(entityIndex), Repo);

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value)) ClearValueNoEventForRelation(entityIndex);
            else
            {
                value = value.Trim();
                var rowRef = BGFieldViewRelationSingle.StringToRowRef(value);

                ReverseSetRelated(entityIndex, rowRef);
                SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), rowRef);
            }
        }

        //================================================================================================
        //                                              BGFieldRelationA
        //================================================================================================

        /// <inheritdoc/>
        public override void ClearValues() => ReverseCache.Enable(false);

        /// <inheritdoc/>
        public override void MoveEntitiesValues(int fromIndex, int toIndex, int numberOfValues)
        {
            //we call it because related entities can be ordered
            ReverseCache.MarkDirty();
        }
        
        //================================================================================================
        //                                              BGFieldCachedA
        //================================================================================================

        /// <inheritdoc />
        public override void ForEachValue(Action<int> action)
        {
            var count = Meta.CountEntities;
            for (var i = 0; i < count; i++)
            {
                if (GetStoredValue(i).IsEmpty) continue;
                action(i);
            }
        }

        /// <inheritdoc/>
        public override void OnDelete() => ClearValues();

        /// <inheritdoc />
        public override void ClearValue(int entityIndex)
        {
            ReverseRemoveRelated(entityIndex);
            if (events.On)
            {
                if (entityIndex >= Meta.CountEntities) ThrowIndexOutOfBoundOnWrite(this, entityIndex);
                var entity = MetaTyped.GetEntityTyped(entityIndex);
                var oldValue = GetRawStoredValue(entity);
                if (!oldValue.IsEmpty)
                {
                    SetRawStoredValue(entity, BGRowRef.Empty);
                    FireStoredValueChanged(entity, oldValue, BGRowRef.Empty);
                }
            }
            else ClearValueNoEvent(entityIndex);
        }

        //clear value with no event
        protected void ClearValueNoEvent(int entityIndex) => SetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex), BGRowRef.Empty);

        /// <inheritdoc/>
        [Obsolete("Use CloneTo(BGCloneContextField context) instead")]
        public override BGField CloneTo(BGMetaEntity meta, bool copyValues) => CloneTo(new BGCloneContextField(meta, copyValues));

        /// <inheritdoc/>
        public override BGField CloneTo(BGCloneContextField context)
        {
            var clone = base.CloneTo(context);
            context.OnAfterFieldCreated?.Invoke(clone);
            if (context.copyValues) Meta.ForEachEntity(entity => clone.CopyValue(this, entity.Id, entity.Index, entity.Id));

            return clone;
        }


        /// <inheritdoc/>
        public BGRowRef GetStoredValue(int index) => GetRawStoredValue(MetaTyped.GetEntityTyped(index));


        /// <inheritdoc />
        public override void CopyValue(BGField fromField, BGId fromEntityId, int fromEntityIndex, BGId toEntityId)
            => CopyValue(new BGCopyCellRequest
            {
                FromField = fromField,
                FromEntityIndex = fromEntityIndex,
                ToEntityIndex = Meta.FindEntityIndex(toEntityId),
            });

        /// <inheritdoc />
        public override void DuplicateValue(BGId fromEntityId, int fromEntityIndex, BGId toEntityId) =>
            CopyValue(this, fromEntityId, fromEntityIndex, toEntityId);


        /// <inheritdoc />
        public override bool AreStoredValuesEqual(BGField field, int myEntityIndex, int otherEntityIndex)
        {
            if (!(field is BGStorageI<BGRowRef> typed)) return false;

            if (myEntityIndex >= Meta.CountEntities) ThrowIndexOutOfBoundOnRead(this, myEntityIndex);
            if (otherEntityIndex >= field.Meta.CountEntities) ThrowIndexOutOfBoundOnRead(field, otherEntityIndex);

            var myValue = GetStoredValue(myEntityIndex);
            var otherValue = typed.GetStoredValue(otherEntityIndex);
            return Equals(myValue, otherValue);
        }

        //================================================================================================
        //                                              BGStorageI
        //================================================================================================
        /// <inheritdoc/>
        public BGRowRef[] CopyRawValues()
        {
            var result = new BGRowRef[Meta.CountEntities];
            for (var i = 0; i < result.Length; i++) result[i] = GetStoredValue(i);
            return result;
        }

        //================================================================================================
        //                                              Events
        //================================================================================================
        /// <summary>
        /// Fire stored value changed event
        /// </summary>
        public void FireStoredValueChanged(BGEntity entity, BGRowRef oldValue, BGRowRef newValue)
        {
            if (events.ConsumeOnChange(MetaId)) return;
            using (var eventArgs = BGEventArgsFieldWithValue<BGEntity, BGRowRef>.GetInstance(entity, this, oldValue, newValue)) FireValueChanged(eventArgs);

            Meta.FireStoredValueChanged(this, entity, oldValue, newValue, true);
            events.FireAnyChange();
        }

        //================================================================================================
        //                                              getters/setters shortcuts
        //================================================================================================
        public TR GetRelatedEntity(BGRowRef rowRef) => rowRef.IsEmpty ? (TR)(object)null : (TR)(object)rowRef.GetEntity(Meta.Repo);

        public void SetRelatedEntity(T entity, ref BGRowRef oldValueId, TR newValue)
        {
            var newValueId = newValue == null ? BGRowRef.Empty : new BGRowRef(newValue.MetaId, newValue.Id);
            var repoEvents = events;
            
            //shortcuts
            if (!ReverseCache.Enabled)
            {
                //this is faster setters if no event processing is required & reverse cache is disabled
                switch (GetEventsState(repoEvents))
                {
                    case BGEventsStateEnum.NoEvents:
                        oldValueId =  newValueId;
                        return;
                    case BGEventsStateEnum.InBatch:
                        if (oldValueId.Equals(newValueId)) return;
                        oldValueId =  newValueId;
                        repoEvents.ConsumeOnChange(MetaId);
                        return;
                    case BGEventsStateEnum.AnyChangeOnly:
                        if (oldValueId.Equals(newValueId)) return;
                        oldValueId =  newValueId;
                        repoEvents.FireAnyChange();
                        return;
                }
            }
            
            ReverseSetRelated(entity.Index, newValueId);
            if (repoEvents.On)
            {
                if (Equals(oldValueId, newValueId)) return;
                var oldValue = oldValueId.IsEmpty ? null : oldValueId.GetEntity(Meta.Repo);
                var newEntity = (BGEntity)(object)newValue;
                FireBeforeValueChanged(entity, oldValue, newEntity);
                oldValueId = newValueId;
                FireValueChanged(entity, oldValue, newEntity);
            }
            else SetRawStoredValue(entity, newValueId);
        }


        //================================================================================================
        //                                              abstract 
        //================================================================================================
        public abstract void SetRawStoredValue(T entity, BGRowRef value);
        public abstract BGRowRef GetRawStoredValue(T entity);
    }
}