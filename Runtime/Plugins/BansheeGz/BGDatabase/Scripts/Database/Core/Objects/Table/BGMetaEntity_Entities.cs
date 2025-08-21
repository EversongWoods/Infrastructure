/*
<copyright file="BGMetaEntity_Entities.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public partial class BGMetaEntity : IEnumerable<BGEntity>
    {
        internal abstract BGEntity[] RawArray { get; }
        
        //do not remove!
        internal BGId NewEntityId
        {
            get
            {
                var entityId = BGId.NewId;
                while (HasEntity(entityId)) entityId = BGId.NewId;
                return entityId;
            }
        }

        /// <summary>
        /// get the very first entity
        /// </summary>
        public abstract BGEntity EntityFirst { get; }

        /// <summary>
        /// get the entity by it's id
        /// </summary>
        public abstract BGEntity this[BGId entityId] { get; }

        /// <summary>
        /// get the entity by it's index
        /// </summary>
        public abstract BGEntity this[int index]{ get; }

        /// <summary>
        /// get the entity by it's name
        /// </summary>
        public abstract BGEntity this[string entityName]{ get; }


        /// <summary>
        /// number of entities
        /// </summary>
        public abstract int CountEntities{ get; }

        //ensure required capacity for rows storage
        internal abstract int EntitiesCapacity{ set; }

        /// <summary>
        /// Batch delete for multiple entities.
        /// </summary>
        public void DeleteEntities(ICollection<BGEntity> entities) => DeleteEntities(new DeleteEntitiesRequest { entities = entities });

        /// <summary>
        /// Batch delete for multiple entities.
        /// </summary>
        public abstract void DeleteEntities(DeleteEntitiesRequest request);


        /// <summary>
        /// Get entity by its id   
        /// </summary>
        public abstract BGEntity GetEntity(BGId entityId);

        /// <summary>
        /// Get entity by its name   
        /// </summary>
        public abstract BGEntity GetEntity(string entityName);

        /// <summary>
        /// Get entity by index   
        /// </summary>
        public abstract BGEntity GetEntity(int index);


        /// <summary>
        /// Iterate all entities, which comply to the filter and apply the action to each of them   
        /// </summary>
        public abstract void ForEachEntity(Action<BGEntity> action, Predicate<BGEntity> filter = null, Comparison<BGEntity> sort = null);


        /// <summary>
        /// Find the first entity, which comply to the filter   
        /// </summary>
        public abstract BGEntity FindEntity(Predicate<BGEntity> filter);

        /// <summary>
        /// Find all entities, which comply to the filter. Pass in your own list as result to get rid of Garbage Collection   
        /// </summary>
        public abstract List<BGEntity> FindEntities(Predicate<BGEntity> filter, List<BGEntity> result = null, Comparison<BGEntity> sort = null);


        /// <summary>
        /// Do not call this method   
        /// </summary>
        public abstract void OnEntityCreate(BGEntity entity);

        /// <summary>
        /// Do not call this method   
        /// </summary>
        // no need to check lazy load here
        internal abstract void OnEntityNameChange(int entityIndex, string oldName, string newName);

        /// <summary>
        /// Do not call this method   
        /// </summary>
        internal abstract void InvalidateNameCache();


        /// <summary>
        /// Does this meta have an entity with specified id?   
        /// </summary>
        public abstract bool HasEntity(BGId entityId);

        /// <summary>
        /// Fill the list with all entities   
        /// </summary>
        public abstract List<BGEntity> EntitiesToList(List<BGEntity> result = null);

        /// <summary>
        /// Find first entity index, which comply to specified filter   
        /// </summary>
        public abstract int FindEntityIndex(Predicate<BGEntity> filter);

        /// <summary>
        /// Find entity index by its id   
        /// </summary>
        public abstract int FindEntityIndex(BGId id);


        /// <summary>
        /// Find entity id by its index   
        /// </summary>
        public abstract BGId FindEntityId(int index);

        /// <summary>
        /// Remove all entities   
        /// </summary>
        public void ClearEntities() => DeleteEntities(EntitiesToList());

        //clear meta and fields storages
        internal abstract void ClearEntitiesInternal();

        //register (add) row
        internal abstract void Register(BGEntity entity);

        //unregister (remove) row
        internal abstract void Unregister(BGEntity entity, bool clearRelations = true);

        /// <summary>
        /// Swap physical order for 2 entities   
        /// </summary>
        public abstract void SwapEntities(int entityIndex1, int entityIndex2);

        /// <summary>
        /// Change physical order by moving "numberOfEntities" entities from fromIndex to toIndex 
        /// </summary>
        public abstract void MoveEntities(int fromIndex, int toIndex, int numberOfEntities);

        //================================================================================================
        //                                              New entity
        //================================================================================================

        /// <summary>
        /// Create a new entity   
        /// </summary>
        public abstract BGEntity NewEntity();

        /// <summary>
        /// Create a new entity with id   
        /// </summary>
        public abstract BGEntity NewEntity(BGId entityId);

        /// <summary>
        /// Create a new entity using information from context   
        /// </summary>
        public abstract BGEntity NewEntity(NewEntityContext context);

        /// <summary>
        /// sort entities 
        /// </summary>
        public abstract void SortEntities(Comparison<BGEntity> comparison);

        //enumerations
        public abstract IEnumerator<BGEntity> GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        internal abstract BGRepoFactoryContext.MetaFactory MetaFactory { set; get; }
        /// <summary>
        /// Context to use while creating a row
        /// </summary>
        public class NewEntityContext
        {
            /// <summary>
            /// Entity ID if present
            /// </summary>
            public readonly BGId? EntityId;

            /// <summary>
            /// Callback to use before new entity event is fired. Can be used for initializing row's fields
            /// </summary>
            public readonly Action<BGEntity> Callback;

            public NewEntityContext(Action<BGEntity> callback) => Callback = callback;

            public NewEntityContext(BGId entityId, Action<BGEntity> callback)
            {
                EntityId = entityId;
                Callback = callback;
            }
        }

        public class DeleteEntitiesRequest
        {
            public ICollection<BGEntity> entities;
            public bool useBatchEvent;
        }
    }
}