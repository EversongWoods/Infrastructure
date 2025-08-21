/*
<copyright file="BGRuntimeEntityFilterI.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGRuntimeEntityFilterI
    {
        bool RequireSortedList { get; }
        void Filter(List<BGEntity> list);
        event Action OnChange;
    }
}