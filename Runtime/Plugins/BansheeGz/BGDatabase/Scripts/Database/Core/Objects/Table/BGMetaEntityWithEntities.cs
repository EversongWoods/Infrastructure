using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public abstract partial class BGMetaEntityWithEntities<T> : BGMetaEntity, BGMetaEntityWithEntitiesI<T> where T : BGEntity
    {
        //this is a dangerous conversion! Can be used only if T==BGEntity . UPD Only on write operations, but this array is not used on write
        internal override BGEntity[] RawArray => StoreItems;
        public T[] RawArrayTyped => StoreItems;

        protected BGMetaEntityWithEntities(BGRepo repo, string name) : base(repo, name)
        {
        }

        protected BGMetaEntityWithEntities(BGRepo repo, BGId id, string name) : base(repo, id, name)
        {
        }

        /// <summary>
        /// get the very first entity
        /// </summary>
        public override BGEntity EntityFirst => StoreCount == 0 ? null : StoreItems[0];

        /// <summary>
        /// get the entity by it's id
        /// </summary>
        public override BGEntity this[BGId entityId] => StoreGet(entityId);

        /// <summary>
        /// get the entity by it's index
        /// </summary>
        public override BGEntity this[int index]
        {
            get
            {
                if (index >= StoreCount) throw new IndexOutOfRangeException("Index is out of bounds, greater or equal to maxIndex, " + index + ">=" + StoreCount);
                return StoreItems[index];
            }
        }

        /// <summary>
        /// get the entity by it's name
        /// </summary>
        public override BGEntity this[string entityName] => StoreGet(entityName);

        /// <summary>
        /// number of entities
        /// </summary>
        public override int CountEntities => StoreCount;

        //ensure required capacity for rows storage
        internal override int EntitiesCapacity
        {
            set => StoreMinCapacity = value;
        }

        /// <summary>
        /// Batch delete for multiple entities.
        /// </summary>
        public override void DeleteEntities(BGMetaEntity.DeleteEntitiesRequest request)
        {
            var entities = request?.entities;
            if (entities == null || entities.Count == 0) return;

            foreach (var entity in entities)
            {
                if (entity == null) throw new BGException("One of the entities, submitted for removal, is null");
                if (entity.Meta != this) throw new BGException("One of the entities, submitted for removal, does not belong to this meta");
                if (entity.IsDeleted) throw new BGException("One of the entities, submitted for removal, already deleted");
            }

            InvalidateNameCache();
            var toRemove = new List<BGEntity>(entities);
            //in desc order
            toRemove.Sort((e1, e2) => e2.Index.CompareTo(e1.Index));

            var allIds = new HashSet<BGId>();
            Exception ex = null;
            var batchEvent = request.useBatchEvent && Repo.Events.On && !Repo.Events.UseAtomicEventsInBatchMode ? Repo.Events.EnsureBatch() : null;
            try
            {
                var entitiesCount = entities.Count;
                for (var i = 0; i < entitiesCount; i++)
                {
                    var entity = toRemove[i];
                    //duplicates handling
                    if (!allIds.Add(entity.Id)) continue;

                    if (batchEvent == null) BGUtil.Catch(ref ex, () => FireEntityBeforeDelete(entity));

                    Unregister(entity, false);
                    entity.Unload();

                    if (batchEvent == null) BGUtil.Catch(ref ex, () => FireEntityDeleted(entity));

                    entity.Index = -1;
                }

                var reverseRelations = RelationsInbound;
                if (reverseRelations.Count > 0)
                    foreach (var reverseRelation in reverseRelations)
                    {
//                    var objects = reverseRelation.GetRelatedIn(allIds);
//                    if (BGUtil.IsEmpty(objects)) continue;
                        var relation = reverseRelation;
                        BGUtil.Catch(ref ex, () => relation.ClearToValue(allIds));
                    }

                if (batchEvent != null)
                {
                    batchEvent.AddMetaWithDeletedEntities(Id);
                    Repo.Events.FireBatchEvent();
                }
            }
            finally
            {
                Repo.Events.ClearBatch();
            }

            if (ex != null) throw ex;
        }

        /// <summary>
        /// Get entity by its id   
        /// </summary>
        public override BGEntity GetEntity(BGId entityId) => StoreGet(entityId);

        /// <summary>
        /// Get entity by its name   
        /// </summary>
        public override BGEntity GetEntity(string entityName) => StoreGet(entityName);

        /// <summary>
        /// Get entity by index   
        /// </summary>
        public override BGEntity GetEntity(int index)
        {
            if (index >= StoreCount) throw new IndexOutOfRangeException("Index is out of bounds, greater or equal to maxIndex, " + index + ">=" + StoreCount);
            return StoreItems[index];
        }


        /// <summary>
        /// Iterate all entities, which comply to the filter and apply the action to each of them   
        /// </summary>
        public override void ForEachEntity(Action<BGEntity> action, Predicate<BGEntity> filter = null, Comparison<BGEntity> sort = null)
        {
            //Co-variant array conversion may cause run-time exception on write operation.
            //there is no write operations, can we ignore this warning?
            ForEachEntity<BGEntity>(StoreItems, StoreCount, action, filter, sort);
        }

        private static void ForEachEntity<TE>(TE[] items, int storeCount, Action<TE> action, Predicate<TE> filter = null, Comparison<TE> sort = null) where TE :BGEntity
        {
            if (sort == null)
            {
                // var storeCount = StoreCount;
                // var items = StoreItems;
                if (filter == null)
                {
                    //do not change to foreach
                    for (var i = 0; i < storeCount; i++)
                    {
                        var entity = items[i];
                        action(entity);
                    }
                }
                else
                {
                    //do not change to foreach
                    for (var i = 0; i < storeCount; i++)
                    {
                        var entity = items[i];
                        if (!filter(entity)) continue;
                        action(entity);
                    }
                }
            }
            else
            {
                var pool = BGListPoolDefault<TE>.I;
                var list = pool.Get();
                try
                {
                    if (filter == null)
                    {
                        for (var i = 0; i < storeCount; i++) list.Add(items[i]);
                    }
                    else
                    {
                        // var storeCount = StoreCount;
                        // var items = StoreItems;
                        //do not change to foreach
                        for (var i = 0; i < storeCount; i++)
                        {
                            var entity = items[i];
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
        }
        
        /// <summary>
        /// Find the first entity, which comply to the filter   
        /// </summary>
        public override BGEntity FindEntity(Predicate<BGEntity> filter)
        {
            if (filter == null) return CountEntities == 0 ? null : GetEntity(0);
            return FindEntity(StoreItems, StoreCount, filter);
        }

        private static TE FindEntity<TE>(TE[] items, int storeCount, Predicate<TE> filter) where TE:BGEntity
        {
            for (var i = 0; i < storeCount; i++)
            {
                var entity = items[i];
                if (filter(entity)) return entity;
            }
            return null;
        }

        /// <summary>
        /// Find all entities, which comply to the filter. Pass in your own list as result to get rid of Garbage Collection   
        /// </summary>
        public override List<BGEntity> FindEntities(Predicate<BGEntity> filter, List<BGEntity> result = null, Comparison<BGEntity> sort = null)
        {
            return FindEntities<BGEntity>(StoreItems, StoreCount, filter, result, sort);
        }

        private static List<TE> FindEntities<TE>(TE[] items, int storeCount, Predicate<TE> filter, List<TE> result = null, Comparison<TE> sort = null) where TE:BGEntity
        {
            if (result == null) result = new List<TE>();
            else result.Clear();

            if (filter == null)
            {
                for (var i = 0; i < storeCount; i++) result.Add(items[i]);
            }
            else
            {
                for (var i = 0; i < storeCount; i++)
                {
                    var entity = items[i];
                    if (filter(entity)) result.Add(entity);
                }
            }
            if (sort != null) result.Sort(sort);
            return result;
        }

        /// <summary>
        /// Do not call this method   
        /// </summary>
        public override void OnEntityCreate(BGEntity entity)
        {
            ForEachField(field => field.OnEntityCreate(entity));
            try
            {
                if (Controller is BGControllerOnEntityAdd onAddController) onAddController.OnEntityAdd(this, entity);
            }
            catch (Exception e)
            {
                Debug.Log("Controller BGControllerOnEntityAdd error, see details below...");
                Debug.LogException(e);
            }
        }

        /// <summary>
        /// Do not call this method   
        /// </summary>
        internal override void OnEntityNameChange(int entityIndex, string oldName, string newName) => StoreOnEntityNameChange(entityIndex, oldName, newName);

        /// <summary>
        /// Do not call this method   
        /// </summary>
        internal override void InvalidateNameCache() => StoreInvalidateNameCache();


        /// <summary>
        /// Does this meta have an entity with specified id?   
        /// </summary>
        public override bool HasEntity(BGId entityId) => StoreContainsKey(entityId);

        /// <summary>
        /// Fill the list with all entities   
        /// </summary>
        public override List<BGEntity> EntitiesToList(List<BGEntity> result = null) => StoreToList(result);

        /// <summary>
        /// Find first entity index, which comply to specified filter   
        /// </summary>
        public override int FindEntityIndex(Predicate<BGEntity> filter)
        {
            for (var i = 0; i < StoreCount; i++)
            {
                var entity = StoreItems[i];
                if (filter(entity)) return i;
            }

            return -1;
        }

        /// <summary>
        /// Find entity index by its id   
        /// </summary>
        public override int FindEntityIndex(BGId id)
        {
            var entity = GetEntity(id);
            return entity?.Index ?? -1;
        }

        /// <summary>
        /// Find entity id by its index   
        /// </summary>
        public override BGId FindEntityId(int index)
        {
            var entity = GetEntity(index);
            return entity?.Id ?? BGId.Empty;
        }

        //clear meta and fields storages
        internal override void ClearEntitiesInternal()
        {
            //mark entities deleted
            var storeCount = StoreCount;
            for (var i = storeCount - 1; i >= 0; i--) StoreItems[i].Unload();

            ForEachField(field => field.ClearValues());
            StoreClear();
        }

        //register (add) row
        internal override void Register(BGEntity entity)
        {
            StoreAdd((T)entity);
            for (var i = 0; i < fields.Count; i++) fields[i].OnEntityAdd(entity);
        }

        //unregister (remove) row
        internal override void Unregister(BGEntity entity, bool clearRelations = true)
        {
            StoreRemove((T)entity);

            Exception ex = null;

            for (var i = 0; i < fields.Count; i++)
            {
                var field = fields[i];
                BGUtil.Catch(ref ex, () => field.OnEntityDelete(entity));
            }

            if (clearRelations)
            {
                var reverseRelations = RelationsInbound;
                if (reverseRelations.Count > 0)
                    foreach (var reverseRelation in reverseRelations)
                    {
                        var relation = reverseRelation;
                        /*
                        var objects = relation.GetRelatedIn(Id);
                        if (BGUtil.IsEmpty(objects)) continue;
                        */

                        BGUtil.Catch(ref ex, () => relation.ClearToValue(entity.Id));
                    }
            }

            if (ex != null) throw ex;
        }

        /// <summary>
        /// Swap physical order for 2 entities   
        /// </summary>
        public override void SwapEntities(int entityIndex1, int entityIndex2)
        {
            if (entityIndex1 == entityIndex2) return;

            var count = CountEntities;
            if (entityIndex1 < 0 || entityIndex2 < 0 || entityIndex1 >= count || entityIndex2 >= count)
                throw new BGException("Invalid entity indexes for swap: $ and $ ", entityIndex1, entityIndex2);

            StoreItems[entityIndex1].Index = entityIndex2;
            StoreItems[entityIndex2].Index = entityIndex1;
            StoreSwap(entityIndex1, entityIndex2);
            for (var i = 0; i < fields.Count; i++) fields[i].Swap(entityIndex1, entityIndex2);

            FireEntitiesOrderChanged();
        }

        /// <summary>
        /// Change physical order by moving "numberOfEntities" entities from fromIndex to toIndex 
        /// </summary>
        public override void MoveEntities(int fromIndex, int toIndex, int numberOfEntities)
        {
            //check input parameters
            if (fromIndex == toIndex) return;
            var count = CountEntities;
            if (numberOfEntities <= 0) throw new BGException("Invalid numberOfEntities: $. It should be more than 0", numberOfEntities);
            if (fromIndex < 0) throw new BGException("Invalid fromIndex: $. It should be equal or more than 0", fromIndex);
            if (fromIndex >= count) throw new BGException("Invalid fromIndex: $. It should be less than number of entities $", fromIndex, count);
            if (fromIndex + numberOfEntities > count)
                throw new BGException("Invalid fromIndex: $. fromIndex + numberOfEntities($) should not exceed the number of entities $", fromIndex,
                    numberOfEntities, count);
            if (toIndex < 0) throw new BGException("Invalid toIndex: $. It should be equal or more than 0", toIndex);
            if (toIndex >= count) throw new BGException("Invalid toIndex: $. It should be less than number of entities $", toIndex, count);
            if (toIndex + numberOfEntities > count)
                throw new BGException("Invalid toIndex: $. toIndex + numberOfEntities($) should not exceed the number of entities $", toIndex, numberOfEntities,
                    count);

            //move physical values
            StoreMoveValues(fromIndex, toIndex, numberOfEntities);

            //reassign indexes
            for (var i = Math.Min(fromIndex, toIndex); i < count; i++) StoreItems[i].Index = i;

            //reassign fields values
            var fieldsCount = fields.Count;
            for (var i = 0; i < fieldsCount; i++) fields[i].MoveEntitiesValues(fromIndex, toIndex, numberOfEntities);

            //fire event
            Repo.Events.FireAnyChange();
        }

        //================================================================================================
        //                                              New entity
        //================================================================================================

        private BGRepoFactoryContext.MetaFactory metaFactory;
        private BGEntity.EntityFactory factory;

        internal override BGRepoFactoryContext.MetaFactory MetaFactory
        {
            get => metaFactory;
            set
            {
                metaFactory = value;
                if (metaFactory != null) factory = metaFactory.EntityFactory;
            }
        }

        /// <summary>
        /// Create a new entity   
        /// </summary>
        public override BGEntity NewEntity()
        {
            FireEntityBeforeAdded();
            var result = factory == null ? new BGEntity(this) : factory.NewEntity(this);
            FireEntityAdded(result);
            return result;
        }

        /// <summary>
        /// Create a new entity with id   
        /// </summary>
        public override BGEntity NewEntity(BGId entityId)
        {
            FireEntityBeforeAdded();
            var result = factory == null ? new BGEntity(this, entityId) : factory.NewEntity(this, entityId);
            FireEntityAdded(result);
            return result;
        }

        /// <summary>
        /// Create a new entity using information from context   
        /// </summary>
        public override BGEntity NewEntity(BGMetaEntity.NewEntityContext context)
        {
            FireEntityBeforeAdded();
            if (context == null) return NewEntity();
            BGEntity result;
            if (context.EntityId != null)
                result = factory == null ? new BGEntity(this, context.EntityId.Value) : factory.NewEntity(this, context.EntityId.Value);
            else result = factory == null ? new BGEntity(this) : factory.NewEntity(this);

            if (context.Callback != null)
            {
                var oldOn = events.On;
                events.On = false;
                try
                {
                    context.Callback(result);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                finally
                {
                    events.On = oldOn;
                }
            }

            FireEntityAdded(result);
            return result;
        }

        /// <summary>
        /// sort entities 
        /// </summary>
        public override void SortEntities(Comparison<BGEntity> comparison)
        {
            Repo.Events.Batch(() =>
            {
                var sorted = StoreToList((List<BGEntity>)null);
                sorted.Sort(comparison);

                var count = sorted.Count;
                for (var i = 0; i < count; i++)
                {
                    var sortedEntity = sorted[i];
                    var regular = StoreItems[i];
                    if (sortedEntity.Index > i) SwapEntities(regular.Index, sortedEntity.Index);
                }
            });
        }

        //====================== Typed
        public T GetEntityTyped(int index)
        {
            if (index >= StoreCount) throw new IndexOutOfRangeException("Index is out of bounds, greater or equal to maxIndex, " + index + ">=" + StoreCount);
            return StoreItems[index];
        }
        public T GetEntityTyped(BGId entityId) => StoreGet(entityId);
        public T GetEntityTyped(string entityName) => StoreGet(entityName);

        public void ForEachEntityTyped(Action<T> action, Predicate<T> filter = null, Comparison<T> sort = null) => ForEachEntity<T>(StoreItems, StoreCount, action, filter, sort);
        public T FindEntityTyped(Predicate<T> filter)
        {
            if (filter == null) return CountEntities == 0 ? null : GetEntityTyped(0);
            return FindEntity(StoreItems, StoreCount, filter);
        }
        public List<T> FindEntitiesTyped(Predicate<T> filter, List<T> result = null, Comparison<T> sort = null) => FindEntities<T>(StoreItems, StoreCount, filter, result, sort);

        //enumerations
        public override IEnumerator<BGEntity> GetEnumerator() => new EntityEnumerator(StoreItems, StoreCount);

        private struct EntityEnumerator : IEnumerator<T>
        {
            private T[] store;
            private readonly int count;
            private int position;

            public EntityEnumerator(T[] store, int count)
            {
                this.store = store;
                this.count = count;
                position = -1;
            }

            public bool MoveNext()
            {
                position++;
                return position < count;
            }

            public void Reset() => position = -1;

            object IEnumerator.Current => Current;

            public void Dispose() => store = null;

            public T Current
            {
                get
                {
                    try
                    {
                        return store[position];
                    }
                    catch (IndexOutOfRangeException)
                    {
                        throw new InvalidOperationException();
                    }
                }
            }
        }
    }
}