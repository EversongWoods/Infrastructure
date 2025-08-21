using System;
using System.Collections;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// This cache for fast values retrieval in reverse relation direction, i.e.
    /// when target entity is provided- the list of all rows, which reference target entity is returned 
    /// </summary>
    public class BGReverseRelationCache
    {
        private Dictionary<BGId, BGReverseRelationCacheValueI> reverseEntityId2Related;

        private readonly BGReverseRelationCacheFieldI relation;

        /// <summary>
        /// Is cache enabled
        /// </summary>
        public bool Enabled => reverseEntityId2Related != null;

        private bool allowDuplicates;
        private bool isOrderIgnored;
        private readonly BGMetaEntity meta;

        /// <summary>
        /// Can result list contains duplicated?
        /// </summary>
        public bool AllowDuplicates
        {
            set
            {
                if (allowDuplicates == value) return;
                allowDuplicates = value;
                Enable(false);
            }
        }
        /// <summary>
        /// is result ordered?
        /// </summary>
        public bool IsOrderIgnored
        {
            set
            {
                if (isOrderIgnored == value) return;
                isOrderIgnored = value;
                Enable(false);
            }
        }


        internal BGReverseRelationCache(BGReverseRelationCacheFieldI relation)
        {
            this.relation = relation;
            this.meta = ((BGField)relation).Meta;
        }

        /// <summary>
        /// enable this cache
        /// </summary>
        public void Enable(bool enabled)
        {
            if (enabled)
            {
                if (reverseEntityId2Related != null) return;
                reverseEntityId2Related = new Dictionary<BGId, BGReverseRelationCacheValueI>(16);
                relation.BuildReverseCache();
                //this is required in multi-threaded environment to ensure all lazily initiated collections are created 
                foreach (var pair in reverseEntityId2Related) pair.Value.Flush();
            }
            else
            {
                reverseEntityId2Related?.Clear();
                reverseEntityId2Related = null;
            }
        }

        /// <summary>
        /// remove related row by its ID
        /// </summary>
        public void RemoveRelated(BGEntity entity, BGId relatedId)
        {
            if (reverseEntityId2Related == null) return;
            if (relatedId.IsEmpty) return;

            if (reverseEntityId2Related.TryGetValue(relatedId, out var value)) value.Remove(entity);
        }

        /// <summary>
        /// remove related row by its ID
        /// </summary>
        public void RemoveRelated(int entityIndex, BGId relatedId)
        {
            if (reverseEntityId2Related == null) return;
            if (relatedId.IsEmpty) return;

            if (reverseEntityId2Related.TryGetValue(relatedId, out var value)) value.Remove(meta[entityIndex]);
        }

        /// <summary>
        /// add related row by its ID
        /// </summary>
        public void AddRelated(int entityIndex, BGId relatedId)
        {
            if (reverseEntityId2Related == null) return;
            if (relatedId.IsEmpty) return;
            Ensure(relatedId).Add(meta.GetEntity(entityIndex));
        }

        /// <summary>
        /// add related row by its ID
        /// </summary>
        public void AddRelated(BGEntity entity, BGId relatedId)
        {
            if (reverseEntityId2Related == null) return;
            if (entity == null) return; //throw new BGException("Can not update reverse relation cache- entity is null");

            Ensure(relatedId).Add(entity);
        }

        /// <summary>
        /// get result list by target entity
        /// </summary>
        public ICollection<BGEntity> Get(BGId relatedId)
        {
            if (reverseEntityId2Related == null) return null;
            return !reverseEntityId2Related.TryGetValue(relatedId, out var value) ? null : value.Entities;
        }

        /// <summary>
        /// remove related entity
        /// </summary>
        public void Remove(BGId relatedId) => reverseEntityId2Related?.Remove(relatedId);

        /// <summary>
        /// mark cache as dirty for provided related entity
        /// </summary>
        public void MarkDirty(BGId relatedId)
        {
            if (reverseEntityId2Related == null) return;
            if (!reverseEntityId2Related.TryGetValue(relatedId, out var value)) return;
            value.MarkDirty();
        }

        /// <summary>
        /// Mark all data as dirty
        /// </summary>
        public void MarkDirty()
        {
            if (reverseEntityId2Related == null) return;
            foreach (var pair in reverseEntityId2Related) pair.Value.MarkDirty();
        }

        /// <summary>
        /// ensures the value is added for provided target entity ID 
        /// </summary>
        internal BGReverseRelationCacheValueI Ensure(BGId entityId)
        {
            if (reverseEntityId2Related.TryGetValue(entityId, out var value)) return value;
            //MS Visual Studio does not compile properly without type case
            if (isOrderIgnored)
                value = allowDuplicates ? (BGReverseRelationCacheValueI)new BGReverseRelationCacheValueMultiNotOrdered() : new BGReverseRelationCacheValueNotOrdered();
            else
                value = allowDuplicates ? (BGReverseRelationCacheValueI)new BGReverseRelationCacheValueMultiOrdered() : new BGReverseRelationCacheValueOrdered();

            reverseEntityId2Related[entityId] = value;
            return value;
        }

        public static void CopyNoGC<T>(ICollection<BGEntity> source, List<T> result) where T : BGEntity
        {
            switch (source)
            {
                case List<BGEntity> list:
                {
                    var count = list.Count;
                    for (var i = 0; i < count; i++) result.Add((T)list[i]);
                    break;
                }
                case HashSet<BGEntity> set:
                {
                    foreach (var entity in set) result.Add((T)entity);
                    break;
                }
                case Dictionary<BGEntity, int>.KeyCollection dictKeys:
                {
                    foreach (var entity in dictKeys) result.Add((T)entity);
                    break;
                    
                }
                default: throw new Exception("Unsupported type " + source.GetType().FullName);
            }
        }
        public static void CopyNoGCForView<T>(ICollection<BGEntity> source, List<T> result)
        {
            switch (source)
            {
                case List<BGEntity> list:
                {
                    var count = list.Count;
                    for (var i = 0; i < count; i++) result.Add((T)(object)list[i]);
                    break;
                }
                case HashSet<BGEntity> set:
                {
                    foreach (var entity in set) result.Add((T)(object)entity);
                    break;
                }
                case Dictionary<BGEntity, int>.KeyCollection dictKeys:
                {
                    foreach (var entity in dictKeys) result.Add((T)(object)entity);
                    break;
                    
                }
                default: throw new Exception("Unsupported type " + source.GetType().FullName);
            }
        }
    }
}