/*
<copyright file="BGControllerOnEntityAdd.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// interface should be implemented by meta object controller. OnEntityAdd method is called when new entity is called
    /// </summary>
    public interface BGControllerOnEntityAdd
    {
        void OnEntityAdd(BGMetaObject source, BGEntity entity);
    }
}