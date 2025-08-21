using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Reverse relational value with duplicates default implementation
    /// </summary>
    internal class BGReverseRelationCacheValueMultiOrdered : BGReverseRelationCacheValueI
    {
        //can these 2 collections be replaced somehow?
        private readonly Dictionary<BGEntity, int> id2Count = new Dictionary<BGEntity, int>();
        private readonly List<BGEntity> list = new List<BGEntity>();
        private bool isDirty;

        /// <inheritdoc/>
        public ICollection<BGEntity> Entities
        {
            get
            {
                if (!isDirty) return list;

                Flush();

                return list;
            }
        }

        internal BGReverseRelationCacheValueMultiOrdered()
        {
        }

        /// <inheritdoc/>
        public void Add(BGEntity entity)
        {
            if (entity == null) return;
            if (!id2Count.TryGetValue(entity, out var count)) id2Count[entity] = 1;
            else id2Count[entity] = count + 1;
            MarkDirty();
        }

        /// <inheritdoc/>
        public void Remove(BGEntity entity)
        {
            if (entity == null) return;
            if (id2Count.TryGetValue(entity, out var count))
            {
                if (count <= 1) id2Count.Remove(entity);
                else id2Count[entity] = count - 1;
            }

            MarkDirty();
        }

        /// <inheritdoc/>
        public void MarkDirty()
        {
            isDirty = true;
            list.Clear();
        }

        /// <inheritdoc/>
        public void Flush()
        {
            if (!isDirty) return;
            isDirty = false;
            list.Clear();
            list.AddRange(id2Count.Keys);
            list.Sort();
        }
    }
}