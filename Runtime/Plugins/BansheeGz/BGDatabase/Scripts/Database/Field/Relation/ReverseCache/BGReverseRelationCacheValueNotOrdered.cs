using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Reverse relational value without duplicates no order implementation
    /// </summary>
    internal class BGReverseRelationCacheValueNotOrdered : BGReverseRelationCacheValueI
    {
        private readonly HashSet<BGEntity> set = new HashSet<BGEntity>();

        /// <inheritdoc/>
        public ICollection<BGEntity> Entities => set;

        internal BGReverseRelationCacheValueNotOrdered()
        {
        }

        /// <inheritdoc/>
        public void Add(BGEntity entity)
        {
            if (entity == null) return;
            set.Add(entity);
        }

        /// <inheritdoc/>
        public void Remove(BGEntity entity)
        {
            if (entity == null) return;
            set.Remove(entity);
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