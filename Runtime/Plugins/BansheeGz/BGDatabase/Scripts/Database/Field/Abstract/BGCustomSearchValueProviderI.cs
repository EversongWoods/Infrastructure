/*
<copyright file="BGCustomSearchValueProviderI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// Field, providing custom value for search
    /// USED in Editor assembly only
    /// </summary>
    public interface BGCustomSearchValueProviderI
    {
        /// <summary>
        /// get custom value for search operator
        /// </summary>
        string GetSearchValue(int entityIndex);
    }
}