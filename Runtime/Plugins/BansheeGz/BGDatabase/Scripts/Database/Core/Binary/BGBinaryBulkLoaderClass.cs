/*
<copyright file="BGBinaryBulkLoaderClass.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// Field with variable value size supporting bulk loading operation
    /// </summary>
    public interface BGBinaryBulkLoaderClass
    {
        /// <summary>
        /// More performant method of binary deserialization (this is by fact is optional micro-optimization)
        /// </summary>
        void FromBytes(BGBinaryBulkRequestClass request);
    }
}