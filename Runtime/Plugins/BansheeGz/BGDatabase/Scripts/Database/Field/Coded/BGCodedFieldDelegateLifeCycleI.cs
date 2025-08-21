/*
<copyright file="BGCodedFieldDelegateLifeCycleI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// interface for programmable delegate to implement to receive life cycle events
    /// </summary>
    public interface BGCodedFieldDelegateLifeCycleI
    {
        void OnLoad(BGCodedFieldDelegateLifeCycleContext context);
        void OnUnload(BGCodedFieldDelegateLifeCycleContext context);
    }
}