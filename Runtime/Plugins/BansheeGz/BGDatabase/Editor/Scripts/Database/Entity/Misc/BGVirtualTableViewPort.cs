/*
<copyright file="BGVirtualTableViewPort.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGVirtualTableViewPort
    {
        //to avoid flickering
        private const int hackOffset = 3;
    
        public int fromRow, toRow, fromColumn, toColumn, spaceTop, spaceBottom, spaceLeft, spaceRight;

        public float viewPortWidth, viewPortHeight, totalWidth, totalHeight;

        private readonly BGScrollView dataScrollView;
        private readonly Action resetAction;

        private Vector2 pos;

        public float pinnedWidth;

        public BGVirtualTableViewPort(BGScrollView dataScrollView, Action resetAction)
        {
            this.dataScrollView = dataScrollView;
            this.resetAction = resetAction;
        }


        public void Reset(float RowHeight, float viewPortWidth, float viewPortHeight, List<BGTableEntitiesColumn> columns, List<BGTableEntitiesColumn> pinnedColumns, int dataCount)
        {
            if (!BGEditorUtility.EventIsLayout) return;

            pinnedWidth = 0;
            if (pinnedColumns.Count > 0)
            {
                foreach (var column in pinnedColumns)
                {
                    var width = column.column.GetWidth();
                    pinnedWidth += width;
                    viewPortWidth -= width;
                }
            }
            this.viewPortWidth = viewPortWidth;
            this.viewPortHeight = viewPortHeight;

            var oldfromRow = fromRow;
            var oldtoRow = toRow;
            var oldfromColumn = fromColumn;
            var oldtoColumn = toColumn;

            //calculate viewport
            //---- height
            var scrollPos = dataScrollView.Position;

            fromRow = Mathf.FloorToInt((scrollPos.y - 1) / RowHeight) - hackOffset;
            if (fromRow < 0) fromRow = 0;
            spaceTop = Mathf.FloorToInt(fromRow * RowHeight);

            toRow = fromRow + Mathf.CeilToInt(viewPortHeight / RowHeight) + 1 + hackOffset * 2;
            spaceBottom = dataCount <= toRow ? 0 : Mathf.FloorToInt((dataCount - toRow) * RowHeight);
            totalHeight = RowHeight * dataCount;


            //---- width
            var currentWidth = 0f;
            fromColumn = -1;
            toColumn = -1;
            var maxOffsetX = scrollPos.x + viewPortWidth;
            var lastVisible = 0f;
            for (var col = 0; col < columns.Count; col++)
            {
                var column = columns[col].column;
                if (column.IsHidden != null && column.IsHidden()) continue;
                var nextCurrentWidth = currentWidth + column.Width;
                if (fromColumn == -1 && nextCurrentWidth > scrollPos.x)
                {
                    fromColumn = col;
                    spaceLeft = Mathf.FloorToInt(currentWidth);
                }

                if (toColumn == -1 && fromColumn != -1 && nextCurrentWidth > maxOffsetX)
                {
                    toColumn = col + 1;
                    lastVisible = nextCurrentWidth;
                }

                currentWidth = nextCurrentWidth;
            }

            totalWidth = currentWidth;

            if (currentWidth > lastVisible) spaceRight = Mathf.FloorToInt(currentWidth - lastVisible);
            else spaceRight = 0;

            if (fromColumn == -1)
            {
                fromColumn = 0;
                spaceLeft = 0;
            }

            if (toColumn == -1)
            {
                toColumn = columns.Count;
                spaceRight = 0;
            }


            if (oldfromColumn != fromColumn ||
                oldfromRow != fromRow ||
                oldtoRow != toRow ||
                oldtoColumn != toColumn) resetAction();
        }
    }
}