/*
<copyright file="BGRelationI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// single table relation interface
    /// </summary>
    public partial interface BGRelationI : BGAbstractRelationI
    {
        /// <summary>
        /// related meta
        /// </summary>
        BGMetaEntity RelatedMeta { get; }

        /// <summary>
        /// related meta ID
        /// </summary>
        BGId ToId { get; }
    }
}