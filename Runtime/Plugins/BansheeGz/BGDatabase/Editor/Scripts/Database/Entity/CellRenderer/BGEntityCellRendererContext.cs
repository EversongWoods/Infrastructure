/*
<copyright file="BGEntityCellRendererContext.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityCellRendererContext
    {
        public readonly string ColumnName;
        public BGField Field;
        public BGEntity Entity;
        public BGFieldViewContext Context;
        internal Action DefaultRenderer;

        public object Value => Field.GetValue(Entity.Index);
        public BGEntityCellRendererContext(string columnName) => ColumnName = columnName;

        public Rect RenderDefault()
        {
            DefaultRenderer();
            var lastRect = GUILayoutUtility.GetLastRect();
            return new Rect(lastRect.xMax - Context.Width, lastRect.y, Context.Width, Context.Height);
        }
    }
}