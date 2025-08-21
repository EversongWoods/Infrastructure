/*
<copyright file="BGEntityCellRendererFilter.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityCellRendererFilter
    {
        public readonly MetaFilter[] MetaFilters;

        public BGEntityCellRendererFilter(params MetaFilter[] metaFilters) => this.MetaFilters = metaFilters;

        public class MetaFilter
        {
            public readonly string MetaName;
            public string[] IncludeFields;
            public string[] ExcludeFields;

            public MetaFilter(string metaName) => MetaName = metaName;
        }
    }
}