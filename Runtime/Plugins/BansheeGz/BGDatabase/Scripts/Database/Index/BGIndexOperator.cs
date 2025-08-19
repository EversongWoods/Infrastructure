/*
<copyright file="BGIndexOperator.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// abstract index operator
    /// </summary>
    public abstract class BGIndexOperator
    {
        //get result for provided storage
        internal abstract void GetResult<T>(List<T> result, BGIndexStorage storage) where T: BGEntity;
    }
}