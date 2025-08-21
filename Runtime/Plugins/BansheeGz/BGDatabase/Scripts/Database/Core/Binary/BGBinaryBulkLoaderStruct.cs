/*
<copyright file="BGBinaryBulkLoaderStruct.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// Field with constant value size supporting bulk loading operation
    /// </summary>
    public interface BGBinaryBulkLoaderStruct
    {
        /// <summary>
        /// More performant method of binary deserialization 
        /// </summary>
        void FromBytes(BGBinaryBulkRequestStruct request);
    }
}