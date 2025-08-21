/*
<copyright file="BGFieldRelationMultipleI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldRelationMultipleI
    {
        /// <summary>
        /// Get related entities for entity with index  entityIndex
        /// </summary>
        List<BGEntity> GetRelatedEntity(int entityIndex);
        
        /// <summary>
        /// Set related entities for entity with index  entityIndex
        /// </summary>
        void SetRelatedEntity(int entityIndex, List<BGEntity> entity);

        /// <summary>
        ///  Get related entities for entity with index  entityIndex
        /// </summary>
        List<T> GetValue<T>(int entityIndex, List<T> result) where T : BGAbstractEntityI;
    }
}