using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// interface for the value for related entities list
    /// </summary>
    internal interface BGReverseRelationCacheValueI
    {
        /// <summary>
        /// get result
        /// </summary>
        ICollection<BGEntity> Entities { get; }

        /// <summary>
        /// add entity to the result list
        /// </summary>
        void Add(BGEntity entity);

        /// <summary>
        /// remove entity from result list
        /// </summary>
        void Remove(BGEntity entity);

        /// <summary>
        /// WE need to get rid of this method
        /// </summary>
        void MarkDirty();

        /// <summary>
        /// WE need to get rid of this  method
        /// </summary>
        void Flush();
    }
}