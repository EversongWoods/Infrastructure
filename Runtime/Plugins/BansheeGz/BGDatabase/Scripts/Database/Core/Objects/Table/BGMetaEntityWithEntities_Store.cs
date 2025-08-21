using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    //this is microoptimization part
    public partial class BGMetaEntityWithEntities<T> where T : BGEntity
    {
        //rows store
        // protected readonly BGStoreMeta<T> Store = new BGStoreMeta<T>();

        protected T[] StoreItems = Array.Empty<T>();
        protected int StoreCount;

        private int StoreMinSize
        {
            set
            {
                if (StoreCount >= value) return;
                StoreMinCapacity = value;
                StoreCount = value;
            }
        }

        private int StoreMinCapacity
        {
            set
            {
                if (StoreItems.Length >= value) return;
                var newCapacity = StoreItems.Length == 0 ? 4 : StoreItems.Length * 2;
                if (newCapacity < value) newCapacity = value;
                var newItems = new T[newCapacity];
                if (StoreCount > 0) Array.Copy(StoreItems, 0, newItems, 0, StoreCount);
                StoreItems = newItems;
            }
        }

        /// <summary>
        /// Get object by its index
        /// </summary>
        private T StoreGet(int index)
        {
            if (index >= StoreCount) throw new IndexOutOfRangeException("Index is out of bounds, greater or equal to maxIndex, " + index + ">=" + StoreCount);
            return StoreItems[index];
        }

        /// <summary>
        /// Clear internal storage
        /// </summary>
        private void StoreClear()
        {
            StoreItems = Array.Empty<T>();
            StoreCount = 0;
            if (storeId2Entity != null)
            {
                storeId2Entity.Clear();
                storeId2Entity = null;
            }
            if (storeName2Entity != null)
            {
                storeName2Entity.Clear();
                storeName2Entity = null;
            }
        }

        /// <summary>
        /// add new object to the store
        /// </summary>
        private void StoreAdd(T entity)
        {
            entity.Index = StoreCount;
            StoreMinCapacity = StoreCount + 1;
            StoreItems[StoreCount] = entity;
            StoreCount++;
            storeId2Entity?.Add(entity.Id, entity);
            //should we add it to storeName2Entity? name is null at this point
        }

        /// <summary>
        /// swap 2 objects
        /// </summary>
        private void StoreSwap(int index1, int index2) => (StoreItems[index1], StoreItems[index2]) = (StoreItems[index2], StoreItems[index1]);

        /// <summary>
        /// move the objects 
        /// </summary>
        private void StoreMoveValues(int fromIndex, int toIndex, int numberOfElements)
        {
            var temp = new T[numberOfElements];
            Array.Copy(StoreItems, fromIndex, temp, 0, numberOfElements);
            if (fromIndex > toIndex)
            {
                if (toIndex + numberOfElements < fromIndex) Array.Copy(StoreItems, toIndex, StoreItems, toIndex + numberOfElements, fromIndex - toIndex);
                else
                {
                    var toMove = fromIndex - toIndex;
                    Array.Copy(StoreItems, toIndex, StoreItems, fromIndex + numberOfElements - toMove, toMove);
                }
            }
            else
            {
                if (fromIndex + numberOfElements <= toIndex) Array.Copy(StoreItems, fromIndex + numberOfElements, StoreItems, fromIndex, toIndex - fromIndex);
                else Array.Copy(StoreItems, fromIndex + numberOfElements, StoreItems, fromIndex, toIndex - fromIndex);
            }

            Array.Copy(temp, 0, StoreItems, toIndex, numberOfElements);
        }


        private Dictionary<BGId, T>  storeId2Entity;
        private Dictionary<string, T> storeName2Entity;

        /// <summary>
        /// get entity by id
        /// </summary>
        private T StoreGet(BGId id)
        {
            if (storeId2Entity == null) InitDictionaryById();
            if (!storeId2Entity.TryGetValue(id, out var result)) return null;
            return result;
        }

        /// <summary>
        /// get entity by name
        /// </summary>
        private T StoreGet(string name)
        {
            if (storeName2Entity == null) InitDictionaryByName();
            if (!storeName2Entity.TryGetValue(name, out var result)) return null;
            return result;
        }

        private void InitDictionaryById()
        {
            //this is super costly operation 
            var size = StoreCount;
            storeId2Entity = new BGIdDictionary<T>(size);

            for (var i = 0; i < size; i++)
            {
                var entity = StoreItems[i];
                storeId2Entity[entity.Id] = entity;
            }
        }

        private void InitDictionaryByName()
        {
            //this is super costly operation 
            var size = StoreCount;
            storeName2Entity = new Dictionary<string, T>(size);

            for (var i = size - 1; i >= 0; i--)
            {
                var entity = StoreItems[i];
                if (string.IsNullOrEmpty(entity.Name)) continue;
                storeName2Entity[entity.Name] = entity;
            }
        }

        /// <summary>
        /// remove entity
        /// </summary>
        private void StoreRemove(T entity)
        {
            var index = entity.Index;
            if (index != -1)
            {
                storeId2Entity?.Remove(entity.Id);
                if (storeName2Entity != null)
                {
                    var entityName = entity.Name;
                    if (!string.IsNullOrEmpty(entityName))
                    {
                        var entityUnderName = BGUtil.Get(storeName2Entity, entityName);
                        if (entityUnderName != null && entityUnderName.Id == entity.Id)
                        {
                            var nextEntity = StoreFindNext(index + 1, entityName);
                            if (nextEntity != null) storeName2Entity[entityName] = nextEntity;
                            else storeName2Entity.Remove(entityName);
                        }
                    }
                }

                //remove
                // StoreDeleteAt(index);
                StoreCount--;
                var length = StoreCount - index;
                if (length > 0) Array.Copy(StoreItems, index + 1, StoreItems, index, length);
                StoreItems[StoreCount] = default;

                
                
                var size = StoreCount;
                for (var i = index; i < size; i++) StoreItems[i].Index = i;
            }
        }

        /// <summary>
        /// copy entities data to list
        /// </summary>
        private List<T> StoreToList(List<T> result = null)
        {
            var size = StoreCount;

            if (result == null) result = new List<T>(size);
            else result.Clear();

            // result.AddRange(Items); <-- why not?- ANSWER: because Items can hold more elements than actual Count 
            for (var i = 0; i < size; i++) result.Add(StoreItems[i]);
            return result;
        }

        private List<BGEntity> StoreToList(List<BGEntity> result = null)
        {
            var size = StoreCount;

            if (result == null) result = new List<BGEntity>(size);
            else result.Clear();

            // result.AddRange(Items); <-- why not?- ANSWER: because Items can hold more elements than actual Count 
            for (var i = 0; i < size; i++) result.Add(StoreItems[i]);
            return result;
        }

        /// <summary>
        /// if entity with id exists?
        /// </summary>
        private bool StoreContainsKey(BGId entityId)
        {
            if (storeId2Entity == null) InitDictionaryById();
            return storeId2Entity.ContainsKey(entityId);
        }

        /// <summary>
        /// On entity name change callback. This method should not be called apart from entity name changed event 
        /// </summary>
        private void StoreOnEntityNameChange(int entityIndex, string oldName, string newName)
        {
            if (storeName2Entity == null || string.IsNullOrEmpty(oldName) && string.IsNullOrEmpty(newName) || string.Equals(oldName, newName)) return;

            //this is pretty costly function !! Any idea how to improve?

            var entity = StoreItems[entityIndex];
            var entityId = entity.Id;

            //============== Deal with old name
            if (!string.IsNullOrEmpty(oldName))
            {
                var entityUnderOldName = BGUtil.Get(storeName2Entity, oldName);
                if (entityUnderOldName != null && entityUnderOldName.Id == entityId)
                {
                    //entity was found and it was indeed the current entity 
                    var nextEntity = StoreFindNext(entityIndex + 1, oldName);
                    if (nextEntity != null) storeName2Entity[oldName] = nextEntity;
                    else storeName2Entity.Remove(oldName);
                }
            }


            //============== Deal with new name
            if (!string.IsNullOrEmpty(newName))
            {
                var entityWithNewName = BGUtil.Get(storeName2Entity, newName);
                if (entityWithNewName == null || entityWithNewName.Id == entityId) storeName2Entity[newName] = entity;
                else if (entityIndex < entityWithNewName.Index) storeName2Entity[newName] = entity;
            }
        }

        private T StoreFindNext(int startIndex, string name)
        {
            for (var i = startIndex; i < StoreCount; i++)
            {
                var e = StoreItems[i];
                if (string.IsNullOrEmpty(e.Name) || !string.Equals(e.Name, name)) continue;
                return e;
            }

            return null;
        }

        private void StoreInvalidateNameCache() => storeName2Entity = null;
    }
}