/*
<copyright file="BGFieldRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;

namespace Origine.BGDatabase
{
    /// <summary>
    /// single relation Field 
    /// </summary>
    [FieldDescriptor(Name = "relationSingle", Folder = "Relation", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerRelationSingle")]
    public partial class BGFieldRelationSingle : BGFieldRelationSA<BGEntity, BGId>, BGFieldRelationSingleContract
    {
        public const ushort CodeType = 46;
        public override ushort TypeCode => CodeType;

        public override bool CanBeUsedAsKey => true;


        //for new
        public BGFieldRelationSingle(BGMetaEntity meta, string name, BGMetaEntity to) : base(meta, name, to)
        {
        }

        //for existing
        internal BGFieldRelationSingle(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Callbacks
        //================================================================================================
        /// <inheritdoc/>
        public override void OnEntityDelete(BGEntity entity)
        {
            //do not use index as argument to ReverseCache because it's not valid at this point
            if (ReverseCache.Enabled) ReverseCache.RemoveRelated(entity, StoreGet(entity.Index));
            base.OnEntityDelete(entity);
        }

        //================================================================================================
        //                                              Value
        //================================================================================================
        //use it only in get value method!
        private BGMetaEntity metaToCached;

        /// <inheritdoc />
        public override BGEntity this[int entityIndex]
        {
            get
            {
                //micro-optimization code copied from base class
                if (entityIndex >= StoreCount) ThrowIndexOutOfBoundOnRead(this, entityIndex);
                var entityId = StoreItems[entityIndex];
                if (metaToCached == null) metaToCached = To;
                return entityId.IsEmpty ? null : metaToCached[entityId];
            }
            set
            {
                if (value != null && value.Meta.Id != toId) throw new BGException("Can not assign related entity: meta is wrong! Expected $, actual $", RelatedMeta.Name, value.Meta.Name);
                var valueId = value?.Id ?? BGId.Empty;
                var repoEvents = events;

                //shortcuts
                if (!ReverseCache.Enabled)
                {
                    //this is faster setters if no event processing is required & reverse cache is disabled
                    switch (GetEventsState(repoEvents))
                    {
                        case BGEventsStateEnum.NoEvents:
                            StoreSet(entityIndex, valueId);
                            return;
                        case BGEventsStateEnum.InBatch:
                            if (StoreGet(entityIndex).Equals(valueId)) return;
                            StoreItems[entityIndex] = valueId;
                            repoEvents.ConsumeOnChange(MetaId);
                            return;
                        case BGEventsStateEnum.AnyChangeOnly:
                            if (StoreGet(entityIndex).Equals(valueId)) return;
                            StoreItems[entityIndex] = valueId;
                            repoEvents.FireAnyChange();
                            return;
                    }
                }

                ReverseSetRelated(entityIndex, valueId);
                if (repoEvents.On)
                {
                    var oldValue = this[entityIndex];
                    if (Equals(value, oldValue)) return;
                    var entity = Meta[entityIndex];
                    FireBeforeValueChanged(entity, oldValue, value);
                    StoreSet(entityIndex, valueId);
                    FireValueChanged(entity, oldValue, value);
                }
                else StoreSet(entityIndex, valueId);
            }
        }

        /// <inheritdoc />
        public BGEntity GetRelatedEntity(int entityIndex) => this[entityIndex];

        /// <inheritdoc />
        public void SetRelatedEntity(int entityIndex, BGEntity entity) => this[entityIndex] = entity;

        /*
        /// <inheritdoc />
        public override void CopyValue(BGField fieldFrom, BGId entityId, int entityIndex)
        {
            var cached = (BGFieldRelationSingle) fieldFrom;

            BGId relatedId;
            if (cached.Store.TryGetValue(entityId,out relatedId)) Store[entityId] = relatedId;
            else ClearValueNoEvent(entityId);
        }
*/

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
        public override void SetStoredValue(int entityIndex, BGId value)
        {
            ReverseSetRelated(entityIndex, value);
            base.SetStoredValue(entityIndex, value);
        }

        /// <inheritdoc />
        public override void CopyValue(BGCopyCellRequest request)
        {
            request.Copy(this, () =>
            {
                var value = ((BGFieldRelationSingleContract)request.FromField).GetStoredValue(request.FromEntityIndex);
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
            if (!related.IsEmpty) ReverseCache.MarkDirty(related);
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
                ReverseCache.Ensure(val).Add(Meta[index]);
            });
        }

        private void ReverseSetRelated(int entityIndex, BGId value)
        {
            if (!ReverseCache.Enabled) return;
            var oldValue = GetStoredValue(entityIndex);
            if (value == oldValue) return;

            ReverseCache.RemoveRelated(entityIndex, oldValue);
            ReverseCache.AddRelated(entityIndex, value);
        }

        private void ReverseRemoveRelated(int index) => ReverseCache.RemoveRelated(index, StoreGet(index));

        //================================================================================================
        //                                              Relation
        //================================================================================================
        /// <inheritdoc />
        public override void ClearToValue(BGId id)
        {
            ClearToValue(id, ReverseCache, this, entity =>
            {
                StoreSet(entity.Index, BGId.Empty);
                FireStoredValueChanged(entity, id, BGId.Empty);
            });
        }

        internal static void ClearToValue(BGId id, BGReverseRelationCache ReverseCache, BGFieldRelationSingleContract field, Action<BGEntity> setter)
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
                            setter(e);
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
                    if (value != id) continue;
                    setter(meta.GetEntity(i));
                }
            }
        }

        /// <inheritdoc />
        public override void ClearToValue(HashSet<BGId> entityIds)
        {
            Exception exception = null;
            ClearToValue(entityIds, ReverseCache, this, (entity, oldValue) =>
            {
                StoreSet(entity.Index, BGId.Empty);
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

        internal static void ClearToValue(HashSet<BGId> entityIds, BGReverseRelationCache ReverseCache, BGFieldRelationSingleContract field, Action<BGEntity, BGId> setter)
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
                            var oldValue = field.GetStoredValue(e.Index);
                            if (oldValue.IsEmpty) continue;
                            setter(e, oldValue);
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
                    if (!entityIds.Contains(value)) continue;
                    setter(meta[i], value);
                }
            }
        }


        /// <inheritdoc />
        public override List<BGEntity> GetRelatedIn(BGId entityId, List<BGEntity> result = null) => GetRelatedIn(entityId, ReverseCache, this, result);

        internal static List<BGEntity> GetRelatedIn(BGId entityId, BGReverseRelationCache ReverseCache, BGFieldRelationSingleContract field, List<BGEntity> result = null)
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

        public override List<T> GetRelatedInGeneric<T>(BGId entityId, List<T> result) => GetRelatedInGeneric<T>(entityId, ReverseCache, result);

        internal static List<T> GetRelatedInGeneric<T>(BGId entityId, BGReverseRelationCache ReverseCache, List<T> result) where T : BGEntity
        {
            ReverseCache.Enable(true);
            var list = ReverseCache.Get(entityId);
            if (result != null)
            {
                result.Clear();
                if (list != null) BGReverseRelationCache.CopyNoGC(list, result);
            }
            else if (list == null) result = new List<T>();
            else
            {
                result = new List<T>(list.Count);
                BGReverseRelationCache.CopyNoGC(list, result);
            }

            return result;
        }


        /// <inheritdoc/>
        public override List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, List<BGEntity> result = null) => GetRelatedIn(entityIds, ReverseCache, this, result);

        internal static List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, BGReverseRelationCache ReverseCache, BGFieldRelationSingleContract field, List<BGEntity> result = null)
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

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex)
        {
            var relatedId = StoreItems[entityIndex];
            return relatedId == BGId.Empty ? null : relatedId.ToByteArray();
        }

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count != 16) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var id1 = new BGId(segment.Array, segment.Offset);
                ReverseSetRelated(entityIndex, id1);
                StoreItems[entityIndex] = id1;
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
                StoreItems[cellRequest.EntityIndex] = new BGId(array, cellRequest.Offset);
            }
        }

        /// <inheritdoc />
        public override string ToString(int entityIndex)
        {
            var toEntityId = StoreItems[entityIndex];
            if (toEntityId == BGId.Empty) return "";
            var meta = To;
            return IdToString(toEntityId, meta?[toEntityId]);
        }

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value)) ClearValueNoEventForRelation(entityIndex);
            else
            {
                var id1 = IdFromString(value);
                if (ReverseCache.Enabled) ReverseSetRelated(entityIndex, id1);
                StoreItems[entityIndex] = id1;
            }
        }

        public static string IdToString(BGId entityId, BGEntity entity)
        {
            var toEntityIdString = entityId.ToString();
            if (entity == null || string.IsNullOrEmpty(entity.Name)) return toEntityIdString;
            var result = entity.Name.Trim() + ValueIdSeparator + toEntityIdString;
            return result;
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldRelationSingle(meta, id, name);
    }
}