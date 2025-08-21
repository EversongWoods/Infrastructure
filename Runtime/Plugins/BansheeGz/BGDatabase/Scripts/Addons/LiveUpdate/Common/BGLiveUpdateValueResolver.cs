/*
<copyright file="BGLiveUpdateValueResolver.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// Interface for converting remote data value to the database field value
    /// </summary>
    public interface BGLiveUpdateValueResolver
    {
        /// <summary>
        /// Convert remote cell value to the database field value 
        /// </summary>
        string Resolve(BGField field, string value);
    }
}