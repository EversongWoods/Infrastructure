/*
<copyright file="BGCachedEntityProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGCachedEntityProvider
    {
        private readonly List<BGEntity> result = new List<BGEntity>();
        private readonly Func<List<BGEntity>> providerDelegate;
        private bool refreshRequested;

        public List<BGEntity> Result => result;

        public bool RefreshRequested
        {
            private get { return refreshRequested; }
            set { refreshRequested = value; }
        }

        public bool SortFieldValueChanged { get; set; }

        public BGCachedEntityProvider(Func<List<BGEntity>> providerDelegate)
        {
            this.providerDelegate = providerDelegate;
            RefreshRequested = true;
        }

        public List<BGEntity> Provide()
        {
            if (!RefreshRequested) return result;

            result.Clear();
            var delegateResult = providerDelegate();
            if (delegateResult != null) result.AddRange(delegateResult);
            RefreshRequested = false;
            SortFieldValueChanged = false;
            return result;
        }
    }
}