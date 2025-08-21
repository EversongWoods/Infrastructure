using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Reverse relational value without duplicates default implementation
    /// </summary>
    internal class BGReverseRelationCacheValueOrdered : BGReverseRelationCacheValueI
    {
        //can these 2 collections be replaced somehow?
        private readonly HashSet<BGEntity> set = new HashSet<BGEntity>();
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

        internal BGReverseRelationCacheValueOrdered()
        {
        }

        /// <inheritdoc/>
        public void Add(BGEntity entity)
        {
            if (entity == null) return;
            if (!set.Add(entity)) return;
            MarkDirty();
        }

        /// <inheritdoc/>
        public void Remove(BGEntity entity)
        {
            if (entity == null) return;
            if (!set.Remove(entity)) return;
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
            list.AddRange(set);
            list.Sort();
        }
    }
}