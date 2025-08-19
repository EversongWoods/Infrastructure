/*
<copyright file="BGLazyLoaderMetaI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// Lazy loader for meta
    /// </summary>
    public partial interface BGLazyLoaderMetaI
    {
        /// <summary>
        /// Get entity id by it's index
        /// </summary>
        BGId GetId(int index);

        /// <summary>
        /// Load entity data by its id
        /// </summary>
        void Load(BGId id);

        /// <summary>
        /// Load entity data by its index
        /// </summary>
        void Load(int currentEntityIndex);

        /// <summary>
        /// Check if entity with specified id is loaded ot not
        /// </summary>
        /// <param name="id"></param>
        bool IsLoaded(BGId id);

        /// <summary>
        /// Check if entity with specified index is loaded ot not
        /// </summary>
        bool IsLoaded(int currentEntityIndex);

        /// <summary>
        /// Find current entity index by its id
        /// </summary>
        int GetCurrentIndex(BGId id);

        /// <summary>
        /// is there any data for entity with specified id
        /// </summary>
        bool ContainsKey(BGId id);

        /// <summary>
        /// Load all data, which is not currentlyt loaded
        /// </summary>
        void LoadAll();
    }
}