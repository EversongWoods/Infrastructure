/*
<copyright file="BGFieldManyRelationsSingle.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// many tables single relation Field 
    /// </summary>
    [FieldDescriptor(Name = "manyTablesRelationSingle", Folder = "Relation", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerManyRelationsSingle")]
    public class BGFieldManyRelationsSingle : BGFieldRelationMA<BGEntity, BGRowRef>, BGFieldManyRelationsSingleContract
    {
        public const ushort CodeType = 43;

        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;

        //for new
        public BGFieldManyRelationsSingle(BGMetaEntity meta, string name, List<BGMetaEntity> to) : base(meta, name, to)
        {
        }

        //for existing
        internal BGFieldManyRelationsSingle(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Callbacks
        //================================================================================================
        /// <inheritdoc/>
        public override void OnEntityDelete(BGEntity entity)
        {
            //do not use index as argument to ReverseCache because it's not valid at this point
            if (ReverseCache.Enabled)
            {
                var rowRef = StoreGet(entity.Index);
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
                //micro-optimization code copied from base class
                if (entityIndex >= StoreCount) ThrowIndexOutOfBoundOnRead(this, entityIndex);
                var rowRef = StoreItems[entityIndex];
                return rowRef.IsEmpty ? null : rowRef.GetEntity(Repo);
            }
            set
            {
                BGRowRef rowRef;
                if (value == null) rowRef = BGRowRef.Empty;
                else
                {
                    CheckMetaId(value);
                    rowRef = new BGRowRef(value);
                }
                
                var repoEvents = events;

                //shortcuts
                if (!ReverseCache.Enabled)
                {
                    //this is faster setters if no event processing is required & reverse cache is disabled
                    switch (GetEventsState(repoEvents))
                    {
                        case BGEventsStateEnum.NoEvents:
                            StoreSet(entityIndex, rowRef);
                            return;
                        case BGEventsStateEnum.InBatch:
                            if (GetStoredValue(entityIndex) == rowRef) return;
                            StoreItems[entityIndex] = rowRef;
                            repoEvents.ConsumeOnChange(MetaId);
                            return;
                        case BGEventsStateEnum.AnyChangeOnly:
                            if (GetStoredValue(entityIndex) == rowRef) return;
                            StoreItems[entityIndex] = rowRef;
                            repoEvents.FireAnyChange();
                            return;
                    }
                }


                ReverseSetRelated(entityIndex, rowRef);
                if (repoEvents.On)
                {
                    var oldValue = this[entityIndex];
                    if (Equals(value, oldValue)) return;
                    var entity = Meta[entityIndex];
                    FireBeforeValueChanged(entity, oldValue, value);
                    StoreSet(entityIndex, rowRef);
                    FireValueChanged(entity, oldValue, value);
                }
                else StoreSet(entityIndex, rowRef);
            }
        }

        /// <inheritdoc />
        public BGEntity GetRelatedEntity(int entityIndex) => this[entityIndex];

        /// <inheritdoc />
        public void SetRelatedEntity(int entityIndex, BGEntity entity) => this[entityIndex] = entity;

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
        public override void SetStoredValue(int entityIndex, BGRowRef value)
        {
            ReverseSetRelated(entityIndex, value);
            base.SetStoredValue(entityIndex, value);
        }

        /// <inheritdoc />
        public override void CopyValue(BGCopyCellRequest request)
        {
            request.Copy(this, () =>
            {
                var value = ((BGFieldManyRelationsSingleContract)request.FromField).GetStoredValue(request.FromEntityIndex);
                ReverseSetRelated(request.ToEntityIndex, value);
                StoreSet(request.ToEntityIndex, value);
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

            base.Swap(entityIndex1, entityIndex2);
        }

        private void MarkReverseDirty(int index)
        {
            var related = StoreGet(index);
            if (!related.IsEmpty) ReverseCache.MarkDirty(related.EntityId);
        }

        //================================================================================================
        //                                              Reverse cache
        //================================================================================================
        /// <inheritdoc/>
        public override void BuildReverseCache()
        {
            StoreForEachKeyValue((index, val) =>
            {
                if (val.IsEmpty) return;
                var value = ReverseCache.Ensure(val.EntityId);
                value.Add(Meta[index]);
            });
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
            var tuple = StoreGet(index);
            if (!tuple.IsEmpty) ReverseCache.RemoveRelated(index, tuple.EntityId);
        }

        //================================================================================================
        //                                              Relation
        //================================================================================================
        /// <inheritdoc />
        public override void ClearToValue(BGId id)
        {
            ClearToValue(id, ReverseCache, this, (entity, oldValue) =>
            {
                StoreSet(entity.Index, BGRowRef.Empty);
                FireStoredValueChanged(entity, oldValue, BGRowRef.Empty);
            });
        }

        internal static void ClearToValue(BGId id, BGReverseRelationCache ReverseCache, BGFieldManyRelationsSingleContract field, Action<BGEntity, BGRowRef> setter)
        {
            if (ReverseCache.Enabled)
            {
                var list = ReverseCache.Get(id);
                if (list != null)
                    try
                    {
                        foreach (var e in list)
                        {
                            var oldValue = field.GetStoredValue(e.Index);
                            if (oldValue.IsEmpty) continue;
                            setter(e, oldValue);
                        }
                    }
                    finally
                    {
                        ReverseCache.Remove(id);
                    }
            }
            else
            {
                var meta = field.Meta;
                for (var i = 0; i < meta.CountEntities; i++)
                {
                    var value = field.GetStoredValue(i);
                    if (value.IsEmpty || value.EntityId != id) continue;
                    setter(meta.GetEntity(i), value);
                }
            }
        }


        /// <inheritdoc />
        public override void ClearToValue(HashSet<BGId> entityIds)
        {
            Exception exception = null;
            ClearToValue(entityIds, ReverseCache, this, (entity, oldValue) =>
            {
                StoreSet(entity.Index, BGRowRef.Empty);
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

        internal static void ClearToValue(HashSet<BGId> entityIds, BGReverseRelationCache ReverseCache, BGFieldManyRelationsSingleContract field, Action<BGEntity, BGRowRef> setter)
        {
            if (entityIds == null || entityIds.Count == 0) return;
            if (ReverseCache.Enabled)
                foreach (var id in entityIds)
                {
                    var list = ReverseCache.Get(id);
                    if (list != null)
                    {
                        foreach (var e in list)
                        {
                            var value = field.GetStoredValue(e.Index);
                            if (value.IsEmpty) continue;
                            setter(e, value);
                        }

                        ReverseCache.Remove(id);
                    }
                }
            else
            {
                var meta = field.Meta;
                for (var i = 0; i < meta.CountEntities; i++)
                {
                    var value = field.GetStoredValue(i);
                    if (value.IsEmpty || !entityIds.Contains(value.EntityId)) continue;
                    setter(meta.GetEntity(i), value);
                }
            }
        }

        /// <inheritdoc />
        public override List<BGEntity> GetRelatedIn(BGId entityId, List<BGEntity> result = null) => GetRelatedIn(entityId, ReverseCache, result);

        internal static List<BGEntity> GetRelatedIn(BGId entityId, BGReverseRelationCache ReverseCache, List<BGEntity> result = null)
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

        internal static List<T> GetRelatedInGeneric<T>(BGId entityId, BGReverseRelationCache ReverseCache, List<T> result = null)
        {
            ReverseCache.Enable(true);
            var list = ReverseCache.Get(entityId);

            if (result == null) result = new List<T>(list?.Count ?? 0);
            else result.Clear();

            if (list != null) BGReverseRelationCache.CopyNoGCForView(list, result);

            return result;
        }

        /// <inheritdoc/>
        public override List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, List<BGEntity> result = null) => GetRelatedIn(entityIds, ReverseCache, result);

        internal static List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, BGReverseRelationCache ReverseCache, List<BGEntity> result = null)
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
            else
            {
                result.Clear();
                result.AddRange(set);
            }

            return result;
        }

        /// <inheritdoc/>
        protected override void OnRemoveRelatedMeta(BGMetaEntity metaEntity)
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
            var rowRef = StoreItems[entityIndex];
            if (rowRef.IsEmpty) return null;
            return rowRef.ToBytes();
        }

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count != 32) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var rowRef = new BGRowRef(segment);
                ReverseSetRelated(entityIndex, rowRef);
                StoreItems[entityIndex] = rowRef;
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
                if (cellRequest.Count != 32) ClearValueNoEventForRelation(cellRequest.EntityIndex);
                else StoreItems[cellRequest.EntityIndex] = new BGRowRef(array, cellRequest.Offset);
            }
        }

        /// <inheritdoc />
        public override string ToString(int entityIndex)
        {
            var rowRef = StoreItems[entityIndex];
            return RowRefToString(rowRef, Repo);
        }

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value)) ClearValueNoEventForRelation(entityIndex);
            else
            {
                value = value.Trim();
                var rowRef = StringToRowRef(value);

                ReverseSetRelated(entityIndex, rowRef);
                StoreItems[entityIndex] = rowRef;
            }
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldManyRelationsSingle(meta, id, name);

        //================================================================================================
        //                                              Utils
        //================================================================================================
    }
}