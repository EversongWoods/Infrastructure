/*
<copyright file="BGRuntimeTable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimeTable<T> : BGRuntimeView
    {
        private readonly BGRuntimeScrollView scrollView;
        protected readonly List<TableColumn> columns = new List<TableColumn>();
        public Func<List<T>> Provider;
        private TableColumn resizingColumn;
        private Rect[] rects;
        private BGTableColumnContext[] contexts;

        protected Action OnAdd;
        protected Vector2? ViewPort;
        private List<T> data;
        private Vector2 scrollPos;
        private Tuple<int, int> startEndColumns;
        private float startResizePos;
        private float startResizeSize;

        protected virtual int RowHeight => BGRuntimeUtility.MinHeight;

        public BGRuntimeTable()
        {
            scrollView = new BGRuntimeScrollView(MyGui);
        }

        protected void Clear()
        {
            columns.Clear();
        }

        public void Add(TableColumn column, int index = -1)
        {
            if (index == -1) columns.Add(column);
            else columns.Insert(index, column);
        }

        public override void Gui()
        {
            DrawHeaders();
            scrollView.Gui();
        }

        public void OnMouseUp()
        {
            resizingColumn = null;
        }

        private void MyGui()
        {
            if (data == null || BGRuntimeUtility.EventIsLayout) data = Provider();
            if (data == null || data.Count == 0) GUILayout.Label("No data", BGRuntimeStyle.Editor_label);
            else
            {
                if (ViewPort == null) NoViewPortGui();
                else ViewPortGui();
            }

            GUILayout.FlexibleSpace();
        }

        private enum Offsets
        {
            StartOffset,
            InsideData,
            EndOffset,
        }

        private void ViewPortGui()
        {
            if (BGRuntimeUtility.EventIsLayout) scrollPos = scrollView.Position;

            var rowHeight = RowHeight;
            var startIndex = 0;
            if (scrollPos.y > rowHeight)
            {
                startIndex = Mathf.FloorToInt(scrollPos.y / rowHeight);
                //space on top
                GUILayout.Space(startIndex * rowHeight);
            }

            var viewPortRowsCount = Mathf.CeilToInt(ViewPort.Value.y / rowHeight);
            int endIndex;
            if (startIndex + viewPortRowsCount >= data.Count) endIndex = data.Count;
            else endIndex = startIndex + viewPortRowsCount;

            int columnStartIndex = 0, columnEndIndex = columns.Count;
            var state = Offsets.StartOffset;
            float startOffset = 0f, endOffset = 0f, offset = 0f;
            var viewPortSizeX = ViewPort.Value.x;
            for (var i = 0; i < columns.Count; i++)
            {
                var column = columns[i];
                switch (state)
                {
                    case Offsets.StartOffset:
                        if (offset + column.Width >= scrollPos.x)
                        {
                            state = Offsets.InsideData;
                            startOffset = offset;
                            columnStartIndex = i;
                        }

                        break;
                    case Offsets.InsideData:
                        if (offset > scrollPos.x + viewPortSizeX)
                        {
                            state = Offsets.EndOffset;
                            columnEndIndex = i;
                            endOffset += column.Width;
                        }

                        break;
                    case Offsets.EndOffset:
                        endOffset += column.Width;
                        break;
                }

                offset += column.Width;
            }

            //this is a hack to get rid of layout errors during column resizing (it does NOT work on Unity 6 for some reason)
            if (resizingColumn != null)
            {
                if (startEndColumns == null) startEndColumns = new Tuple<int, int>(columnStartIndex, columnEndIndex);
                if (startEndColumns.Item1 != columnStartIndex || startEndColumns.Item2 != columnEndIndex)
                {
                    startEndColumns = new Tuple<int, int>(columnStartIndex, columnEndIndex);
                    GUIUtility.ExitGUI();
                }
            }
            
            BGRuntimeUtility.Horizontal(() =>
            {
                if (startOffset > 0) GUILayout.Space(startOffset);
                BGRuntimeUtility.Vertical(() =>
                {
                    for (var index = startIndex; index < endIndex; index++)
                    {
                        var item = data[index];
                        BGRuntimeUtility.Horizontal(() =>
                        {
                            for (var i = columnStartIndex; i < columnEndIndex; i++)
                            {
                                var column = columns[i];
                                column.Gui(item, contexts[i]);
                            }
                        });
                    }
                });
                if (endOffset > 0) GUILayout.Space(endOffset);
            });

            //space at the bottom
            if (endIndex < data.Count) GUILayout.Space((data.Count - endIndex) * rowHeight);
        }

        /*
        private void OldViewPortGui()
        {
            //this block can be implemented easier
            var show = false;
            var pos = scrollView.Position;
            var rowHeight = RowHeight;
            for (var index = 0; index < data.Count; index++)
            {
                if (!show)
                {
                    var lastPoint = (index + 1) * rowHeight;
                    if (pos.y < lastPoint)
                    {
                        //need to show
                        show = true;
                        //empty space
                        if (index > 0) GUILayout.Space(index * rowHeight);
                    }
                }

                if (show)
                {
                    var firstPoint = index * rowHeight;
                    if (pos.y + ViewPort.Value.y < firstPoint)
                    {
                        //empty space
                        var emptyRows = data.Count - index;
                        if (emptyRows > 0) GUILayout.Space(emptyRows * rowHeight);
                        break;
                    }

                    var item = data[index];
                    BGRuntimeUtility.Horizontal(() =>
                    {
                        for (var i = 0; i < columns.Count; i++)
                        {
                            var column = columns[i];
                            column.Gui(item, contexts[i]);
                        }
                    });
                }
            }
        }
        */
        private void NoViewPortGui()
        {
            for (var index = 0; index < data.Count; index++)
            {
                var item = data[index];
                BGRuntimeUtility.Horizontal(() =>
                {
                    for (var i = 0; i < columns.Count; i++)
                    {
                        var column = columns[i];
                        column.Gui(item, contexts[i]);
                    }
                });
            }
        }

        private void DrawHeaders()
        {
            GUILayout.BeginScrollView(new Vector2(scrollView.Position.x, 0), false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            BGRuntimeUtility.Horizontal(() =>
            {
                if (rects == null || rects.Length != columns.Count) rects = new Rect[columns.Count];
                if (contexts == null || contexts.Length != columns.Count) contexts = new BGTableColumnContext[columns.Count];
                for (var i = 0; i < columns.Count; i++)
                {
                    var column = columns[i];
                    GUILayout.Label(column.Name, GetTableHeaderStyle(column, i), BGRuntimeUtility.GetOptions(column.Width, HeaderHeight));
                    rects[i] = GUILayoutUtility.GetLastRect();
                    contexts[i] = new BGTableColumnContext
                    {
                        options = BGRuntimeUtility.GetOptions(column.Width, RowHeight),
                        last = i == columns.Count - 1
                    };
                }

                //resize
                var mousePos = Event.current.mousePosition;
                for (var i = 0; i < columns.Count; i++)
                {
                    var column = columns[i];
                    if (column.SetWidth == null) continue;

                    var lastRect = rects[i];
                    var resizeRect = new Rect(lastRect)
                    {
                        x = lastRect.xMax - 4,
                        width = 8
                    };
                    if (resizeRect.Contains(mousePos))
                    {
                        BGRuntimeUtility.DrawResizeCursor(mousePos, BGBinaryRuntimeResources.BGResizeH.Texture);
                        if (resizingColumn == null)
                        {
                            if (Event.current.type == EventType.MouseDown)
                            {
                                resizingColumn = column;
                                startResizePos = Input.mousePosition.x;
                                startResizeSize = resizingColumn.Width;
                                Event.current.Use();
                            }
                        }
                    }
                }

                if (resizingColumn != null)
                {
                    if (Event.current.type == EventType.MouseUp)
                    {
                        resizingColumn = null;
                        startEndColumns = null;
                    }
                    else
                    {
                        if (Event.current.type == EventType.MouseDrag)
                        {
                            var newValue = startResizeSize + (Input.mousePosition.x - startResizePos);
                            if (newValue > 30) resizingColumn.SetWidth(newValue);
                        }
                    }
                }


                //add button
                if (OnAdd != null && rects != null && rects.Length > 0)
                {
                    if (GUI.Button(new Rect(rects[0]) { width = BGRuntimeUtility.MinHeight }, "", BGRuntimeStyle.ButtonAdd)) OnAdd();
                }

                OnHeaderDraw(rects);

                // to compensate a scrollview 
                GUILayout.Space(BGRuntimeUtility.MinHeight);
            });
            GUILayout.EndScrollView();
        }

        protected virtual int HeaderHeight => BGRuntimeUtility.MinHeight;


        protected virtual void OnHeaderDraw(Rect[] rects)
        {
        }


        protected virtual GUIStyle GetTableHeaderStyle(TableColumn tableColumn, int index)
        {
            return index == columns.Count - 1 ? BGRuntimeStyle.CellHeader : BGRuntimeStyle.CellHeaderLTB;
        }

        public abstract class TableColumn
        {
            public Action<List<T>> Sort;
            public abstract string Name { get; }
            public abstract float Width { get; }
            public Action<float> SetWidth;
            public abstract void Gui(T item, BGTableColumnContext context);
        }

        public class DeleteColumn : TableColumn
        {
            protected readonly Action<T> onClick;
            public override string Name => "D";
            public override float Width => BGRuntimeUtility.MinHeight;

            public DeleteColumn(Action<T> onClick)
            {
                this.onClick = onClick;
            }

            public override void Gui(T item, BGTableColumnContext context)
            {
                GUILayout.Label("", BGRuntimeStyle.Cell, context.options);
                if (!GUI.Button(GUILayoutUtility.GetLastRect(), "", BGRuntimeStyle.ButtonDelete)) return;
                onClick(item);
            }
        }
    }

    public class BGTableColumnContext
    {
        public GUILayoutOption[] options;
        public bool last;
    }
}