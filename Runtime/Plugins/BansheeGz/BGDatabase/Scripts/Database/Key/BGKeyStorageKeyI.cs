/*
<copyright file="BGKeyStorageKeyI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Data container for all key's values
    /// </summary>
    public interface BGKeyStorageKeyI : IEquatable<BGKeyStorageKeyI>
    {
        /// <summary>
        /// Does the key's value at index=index equal to provided value?
        /// </summary>
        bool IsValueEquals(object value, int index);
        
        /// <summary>
        /// Clone this object
        /// </summary>
        BGKeyStorageKeyI Clone();
    }
}