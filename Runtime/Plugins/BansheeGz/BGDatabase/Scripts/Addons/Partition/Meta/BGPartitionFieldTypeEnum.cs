/*
<copyright file="BGPartitionFieldTypeEnum.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase
{
    /// <summary>
    /// All supported partitioning field types
    /// </summary>
    public enum BGPartitionFieldTypeEnum
    {
        Relation,
        Byte,
        Short,
        Int,
        NullableByte,
        NullableShort,
        NullableInt
    }
}