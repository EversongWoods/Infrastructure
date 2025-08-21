/*
<copyright file="BGListI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase
{
    /// <summary>
    /// interface for a field with list value type
    /// </summary>
    public interface BGListI
    {
        int CountValues(int entityIndex);
    }
}