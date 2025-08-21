/*
<copyright file="BGRuntimeEntitySorterI.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGRuntimeEntitySorterI
    {
        void Sort(List<BGEntity> list);
    }
}
