using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Reverse relational value with duplicates not ordered
    /// </summary>
    public class BGReverseRelationCacheValueMultiNotOrdered : BGReverseRelationCacheValueI
    {
        private readonly Dictionary<BGEntity, int> id2Count = new Dictionary<BGEntity, int>();

        /// <inheritdoc/>
        public ICollection<BGEntity> Entities => id2Count.Keys;

        internal BGReverseRelationCacheValueMultiNotOrdered()
        {
        }

        /// <inheritdoc/>
        public void Add(BGEntity entity)
        {
            if (entity == null) return;
            if (!id2Count.TryGetValue(entity, out var count)) id2Count[entity] = 1;
            else id2Count[entity] = count + 1;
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
        }

        /// <inheritdoc/>
        public void MarkDirty()
        {
        }

        /// <inheritdoc/>
        public void Flush()
        {
        }
    }
}