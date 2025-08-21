/*
<copyright file="BGCodedFieldDelegateI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// interface for context delegate implementation to calculate value
    /// </summary>
    public interface BGCodedFieldDelegateI
    {
        
    }
    public interface BGCodedFieldDelegateI<T> : BGCodedFieldDelegateI
    {
        T Get(BGCodedFieldContext context);
    }
}