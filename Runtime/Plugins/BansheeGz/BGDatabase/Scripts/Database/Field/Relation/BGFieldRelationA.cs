/*
<copyright file="BGFieldRelationA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// abstract relation Field 
    /// </summary>
    public abstract partial class BGFieldRelationA<T, TStoreType> : BGFieldCachedA<T, TStoreType>, BGAbstractRelationI, BGFieldWithCustomConfigI, 
        BGReverseRelationCacheFieldI
    {
        public const char ValueIdSeparator = '_';

        protected readonly BGReverseRelationCache ReverseCache;

        //not used?
        public BGMetaEntity From => Meta;

        /// <inheritdoc/>
        public override bool StoredValueIsTheSameAsValueType => false;
        
        protected bool isReversedListOrderIgnored;

        /// <summary>
        /// should reverse list values be ordered 
        /// </summary>
        public bool IsReversedListOrderIgnored
        {
            get => isReversedListOrderIgnored;
            set
            {
                if (isReversedListOrderIgnored == value) return;
                isReversedListOrderIgnored = value;
                ReverseCache.IsOrderIgnored = value;
                events.MetaWasChanged(Meta);
            }
        }

        protected BGFieldRelationA(BGMetaEntity meta, string name) : base(meta, name) => ReverseCache = new BGReverseRelationCache(this);

        protected BGFieldRelationA(BGMetaEntity meta, BGId id, string name) : base(meta, id, name) => ReverseCache = new BGReverseRelationCache(this);

        //================================================================================================
        //                                              reverse cache
        //================================================================================================
        /// <summary>
        /// build internal cache to quickly retrieve values in reverse relational direction 
        /// </summary>
        public abstract void BuildReverseCache();

        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc/>
        public override void ClearValues()
        {
            ReverseCache.Enable(false);
            base.ClearValues();
        }
 
        /// <inheritdoc/>
        public override void MoveEntitiesValues(int fromIndex, int toIndex, int numberOfValues)
        {
            //we call it because related entities can be ordered
            ReverseCache.MarkDirty();
            base.MoveEntitiesValues(fromIndex, toIndex, numberOfValues);
        }

        //================================================================================================
        //                                              Relation
        //================================================================================================
        /// <inheritdoc />
        public abstract List<BGEntity> GetRelatedIn(BGId entityId, List<BGEntity> result = null);

        public abstract List<T1> GetRelatedInGeneric<T1>(BGId entityId, List<T1> result = null) where T1 : BGEntity;

        /// <inheritdoc />
        public abstract List<BGEntity> GetRelatedIn(HashSet<BGId> entityIds, List<BGEntity> result = null);

        /// <inheritdoc />
        public abstract void ClearToValue(BGId entityId);

        /// <inheritdoc />
        public abstract void ClearToValue(HashSet<BGId> entityIds);
    }
}