/*
<copyright file="BGLazyLoaderFieldI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// loader for a field
    /// </summary>
    public partial interface BGLazyLoaderFieldI
    {
        /// <summary>
        /// Meta lazy loader
        /// </summary>
        BGLazyLoaderMetaI LoaderMeta { get; }

        /// <summary>
        /// target field to lazy-load
        /// </summary>
        BGField Field { get; }

        /// <summary>
        /// iterator for not loaded field values.
        /// </summary>
        void ForEachNotLoaded(Action<int> action);

        /// <summary>
        /// Load value at specified index 
        /// </summary>
        void Load(BGId entityId, int index);
    }
}