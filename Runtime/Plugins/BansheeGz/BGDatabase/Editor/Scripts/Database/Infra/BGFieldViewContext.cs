/*
<copyright file="BGFieldViewContext.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldViewContext
    {
        public float Width { get; private set; }
        public float Height { get; private set; }
        public int ColumnIndex { get; set; }
        public int ColumnsCount { get; set; }

        public GUILayoutOption[] Options;

        public bool Last => ColumnIndex == ColumnsCount - 1;

        public Rect LastRect
        {
            get
            {
                var rect = GUILayoutUtility.GetLastRect();
                return new Rect(rect.xMax - Width, rect.y, Width, Height);
            }
        }

        public BGFieldViewContext(float width, float height, int columnIndex, int columnsCount)
        {
            Set(width, height);
            ColumnIndex = columnIndex;
            ColumnsCount = columnsCount;
        }

        public void Set(float width, float height)
        {
            Width = width;
            Height = height;
            Options = BGEditorUtility.GetOptions(Width, Height);
        }

        public void WithWidthHeight(float width, float height, Action action)
        {
            var oldWidth = Width;
            var oldHeight = Height;
            var oldOptions = Options;
            Set(width, height);
            action();
            Width = oldWidth;
            Height = oldHeight;
            Options = oldOptions;
        }
    }
}