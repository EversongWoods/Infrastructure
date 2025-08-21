/*
<copyright file="BGRuntimeEntityCachedProvider.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public class BGRuntimeEntityCachedProvider
    {
        private BGMetaEntity meta;
        private readonly List<BGEntity> result = new List<BGEntity>();
        private readonly List<BGRuntimeEntityFilterI> filters = new List<BGRuntimeEntityFilterI>();
        private readonly List<BGRuntimeEntityFilterI> filtersAfterSort = new List<BGRuntimeEntityFilterI>();
        private readonly BGRuntimeEntitySorterI sorter;
        private bool dirty = true;

        public BGMetaEntity Meta
        {
            get => meta;
            set
            {
                meta = value;
                dirty = true;
            }
        }

        public BGRuntimeEntityCachedProvider(BGRuntimeEntitySorterI sorter, params BGRuntimeEntityFilterI[] entityFilters)
        {
            this.sorter = sorter;
            if (entityFilters != null)
            {
                foreach (var entityFilter in entityFilters)
                {
                    Add(entityFilter);
                    entityFilter.OnChange += FilterChanged;
                }
            }

            BGRepo.I.Events.OnAnyChange += AnyChange;
        }

        public void Add(BGRuntimeEntityFilterI filter)
        {
            if (filter.RequireSortedList) filtersAfterSort.Add(filter);
            else filters.Add(filter);
        }

        private void FilterChanged()
        {
            dirty = true;
        }

        private void AnyChange(object sender, BGEventArgsAnyChange e)
        {
            FilterChanged();
        }

        private void Update()
        {
            dirty = false;
            result.Clear();
            if (meta == null) return;
            meta.FindEntities(null, result);
            foreach (var filter in filters) filter.Filter(result);
            sorter.Sort(result);
            foreach (var filter in filtersAfterSort) filter.Filter(result);
        }

        public List<BGEntity> Provide()
        {
            if (dirty) Update();
            return result;
        }
    }
}