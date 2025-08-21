/*
<copyright file="BGCellContext.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGCellContext : BGRowContext
    {
        public enum ColumnTypeEnum
        {
            Index,
            Delete,
            Field
        }

        public ColumnTypeEnum columnType;
        public bool last;
        public GUIStyle DefaultCellStyle => context.guiCustomization.GetCellStyle(last ? BGRuntimeStyle.Cell : BGRuntimeStyle.CellLB);
        public GUIStyle DefaultButtonCellStyle => context.guiCustomization.GetCellStyle(last ? BGRuntimeStyle.CellButton : BGRuntimeStyle.CellButtonLB);

        public float width;
        public GUILayoutOption[] options;
        public GUIStyle[] styles = new GUIStyle[1];

        public Rect CellRect
        {
            get
            {
                var lastRect = GUILayoutUtility.GetLastRect();
                return new Rect(lastRect) {x = lastRect.xMax - width, width = width};
            }
        }
       
    }
}