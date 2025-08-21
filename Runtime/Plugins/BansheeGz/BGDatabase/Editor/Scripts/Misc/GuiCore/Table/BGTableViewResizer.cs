/*
<copyright file="BGTableViewResizer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTableViewResizer<T> //where T : BGObjectI
    {
        private float resizeColumnWidth;
        private BGTableView<T>.Column resizeColumn;
        private readonly BGResizer resizer;

        public BGTableViewResizer()
        {
            resizer = new BGResizer(true);
        }

        //returns if event was consumed
        public bool Process(BGTableView<T>.Column column, Rect lastRect)
        {
            resizer.Process(new Rect(lastRect.xMax - 4, lastRect.y, 8, lastRect.height),
                startPos =>
                {
                    resizeColumnWidth = column.Width;
                    resizeColumn = column;
                },
                delta =>
                {
                    if (resizeColumn != column) return;
                    var width = resizeColumnWidth + delta;
                    if (width <= BGTableView<T>.MinWidth) return;

                    column.Width = (int)width;
                    GUIUtility.ExitGUI();
                });
            return resizer.Active;
        }

        public void CheckCancellation() => resizer.CheckCancellation();
    }
}