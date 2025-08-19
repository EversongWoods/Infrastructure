/*
<copyright file="BGLazyLoaderRepoI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// Lazy loader for database
    /// </summary>
    public partial interface BGLazyLoaderRepoI
    {
        /// <summary>
        /// Load all data
        /// </summary>
        void Load();
    }
}