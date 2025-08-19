/*
<copyright file="BGManyTablesRelationI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// interface for many tables relational field
    /// </summary>
    public interface BGManyTablesRelationI : BGAbstractRelationI
    {
        /// <summary>
        /// related metas
        /// </summary>
        List<BGMetaEntity> RelatedMetas { get; }

        List<BGId> ToIds { get; }

        /// <summary>
        /// remove related meta
        /// </summary>
        void RemoveRelatedMeta(BGMetaEntity metaEntity);


        /// <summary>
        /// add related meta
        /// </summary>
        void AddRelatedMeta(BGMetaEntity metaEntity);
    }
}