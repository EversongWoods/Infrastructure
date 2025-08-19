/*
<copyright file="BGLazyLoaderMeta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Lazy loader for meta
    /// </summary>
    public partial class BGLazyLoaderMeta : BGLazyLoaderMetaI
    {
        private readonly List<BGLazyLoaderFieldI> loaders = new List<BGLazyLoaderFieldI>();
        private HashSet<BGId> notLoadedSet;
        private Dictionary<BGId, int> entityId2Index;
        private Dictionary<int, BGId> index2EntityId;
        private readonly BGMetaEntity meta;
        private List<BGEntity> entities;
        private List<string> names;
        private ArraySegment<byte> namesSegment;

        public BGLazyLoaderMeta(BGMetaEntity meta, List<BGEntity> entities)
        {
            this.meta = meta;
            this.entities = entities;
        }

        //additional data, required to lazy load entity data
        private void InitDictionaries()
        {
            entityId2Index = new Dictionary<BGId, int>(entities.Count);
            index2EntityId = new Dictionary<int, BGId>(entities.Count);
            notLoadedSet = new HashSet<BGId>();
            for (var i = 0; i < entities.Count; i++)
            {
                var e = entities[i];
                if (e.IsDeleted) continue;
                var id = e.Id;
                entityId2Index.Add(id, i);
                index2EntityId.Add(i, id);
                notLoadedSet.Add(id);
            }

            entities = null;
        }

        /// <inheritdoc />
        public BGId GetId(int index)
        {
            if (entityId2Index == null) InitDictionaries();
            return index2EntityId[index];
        }

        /// <summary>
        /// adds loader for a field 
        /// </summary>
        public void Add(BGLazyLoaderFieldI loader)
        {
            loaders.Add(loader);
        }

        /// <inheritdoc />
        public bool IsLoaded(BGId id)
        {
            if (entityId2Index == null) InitDictionaries();
            return !notLoadedSet.Contains(id);
        }

        /// <inheritdoc />
        public bool IsLoaded(int currentEntityIndex)
        {
            if (meta.IsDeleted) return true;
            if (currentEntityIndex < 0 || meta.CountEntities <= currentEntityIndex) return true;

            if (entityId2Index == null) InitDictionaries();
            return !notLoadedSet.Contains(meta[currentEntityIndex].Id);
        }

        /// <inheritdoc />
        public void Load(BGId id)
        {
            //deleted
            if (meta.IsDeleted) return;

            if (entityId2Index == null) InitDictionaries();

            //no such key
            if (!entityId2Index.TryGetValue(id, out var index)) return;

            var events = meta.Repo.Events;
            var oldEvents = events.On;
            events.On = false;
            notLoadedSet.Remove(id);

            for (var i = 0; i < loaders.Count; i++) loaders[i].Load(id, index);
            events.On = oldEvents;
        }

        /// <inheritdoc />
        public void Load(int currentEntityIndex)
        {
            if (meta.IsDeleted) return;
            if (currentEntityIndex < 0 || meta.CountEntities <= currentEntityIndex) return;

            Load(meta[currentEntityIndex].Id);
        }

        /// <summary>
        /// iterate over each entity id. Can be constrainted to only not loaded 
        /// </summary>
        public void ForEachKey(Action<BGId> action, bool notLoadedOnly)
        {
            if (entityId2Index == null) InitDictionaries();
            foreach (var pair in entityId2Index)
            {
                if (notLoadedOnly && !notLoadedSet.Contains(pair.Key)) continue;
                action(pair.Key);
            }
        }

        /// <inheritdoc />
        public void LoadAll()
        {
            ForEachKey(Load, true);
            foreach (var loader in loaders) loader.Field.Loader = null;
        }

        /// <inheritdoc />
        public bool ContainsKey(BGId id)
        {
            if (entityId2Index == null) InitDictionaries();
            return entityId2Index.ContainsKey(id);
        }

        /// <inheritdoc />
        public int GetCurrentIndex(BGId id)
        {
            if (meta.IsDeleted) return -1;
            return meta.FindEntityIndex(id);
        }
    }
}