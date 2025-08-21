/*
<copyright file="BGColumnWidthHandler.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGColumnWidthHandler<T, TValue> where TValue : BGObjectI
    {
        private readonly Dictionary<T, float> id2Width = new Dictionary<T, float>();

        private readonly float defaultWidth;

        public BGColumnWidthHandler(float defaultWidth = 100)
        {
            this.defaultWidth = defaultWidth;
        }

        public BGTableView<TValue>.Column Bind(BGTableView<TValue>.Column column, T key, int defaultWidth = 0)
        {
            var width = -1f;
            if (column.GetWidth != null) width = column.GetWidth();
            column.GetWidth = () => GetWidth(key);
            column.SetWidth = f => SetWidth(key, f);
            if (width > 0) SetWidth(key, width);
            else if (defaultWidth > 0) SetWidth(key, defaultWidth);
            return column;
        }

        private void SetWidth(T id, float width)
        {
            id2Width[id] = width;
        }

        private float GetWidth(T id)
        {
            if (id2Width.TryGetValue(id, out var width)) return width;
            return defaultWidth;
        }
    }
}