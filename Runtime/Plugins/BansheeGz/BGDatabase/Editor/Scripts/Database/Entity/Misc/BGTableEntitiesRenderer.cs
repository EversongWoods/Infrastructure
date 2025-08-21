/*
<copyright file="BGTableEntitiesRenderer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableEntitiesRenderer
    {
        private static readonly List<Rect> TempRects = new List<Rect>();

        private readonly BGTableEntities table;
        private readonly BGVirtualTableViewPort viewPort;
        private readonly BGScrollView dataScrollView;
        private Vector2 tableScrollPos;
        private Vector2 tableScrollPosAtLayout;

        private readonly BGTableViewResizer<BGEntity> widthResizer = new BGTableViewResizer<BGEntity>();
        private readonly BGTableViewHeightResizer heightResizer = new BGTableViewHeightResizer();

        private readonly List<BGTableEntitiesColumn> scrollableVisibleColumns = new List<BGTableEntitiesColumn>();
        private readonly List<BGTableEntitiesColumn> pinnedColumns = new List<BGTableEntitiesColumn>();
        private readonly List<BGTableEntitiesColumn> columns = new List<BGTableEntitiesColumn>();
        private readonly List<string> pinnedList;

        private Rect lastPinnedHeader;
        private Texture2D splitTexture;

        private Texture2D SplitTexture
        {
            get
            {
                if (splitTexture != null) return splitTexture;
                splitTexture = new Texture2D(3, 1);
                var color = BGStyle.GuiSkin == BGGuiSkin.Dark ? new Color(1, 1, 1, .40f) : new Color(0, 0, 0, .40f);
                var step = color.a / splitTexture.width;
                for (var i = 0; i < splitTexture.width; i++)
                {
                    splitTexture.SetPixel(i, 0, new Color(color.r, color.g, color.b, color.a));
                    color.a -= step;
                }

                splitTexture.Apply();
                return splitTexture;
            }
        }

        public BGTableEntitiesRenderer(BGTableEntities table)
        {
            this.table = table;
            //scroll
            dataScrollView = new BGScrollView();
            dataScrollView.OnChange += BGEditorUtility.ResetKeyboardControl;

            //view port
            viewPort = new BGVirtualTableViewPort(dataScrollView, BGEditorUtility.ResetKeyboardControl);
            //pinned
            pinnedList = BGSettingsEditor.Model.GetPinnedColumns(table.Meta.Id);
        }


        public void Render()
        {
            widthResizer.CheckCancellation();
            heightResizer.CheckCancellation();
           
            //available space
            var window = table.Window ?? BGRepoWindow.Instance;
            //any better method?? this is seriously messed up
            float viewPortWidth;
            float viewPortHeight;
            if (window is BGRepoWindow repoWindow)
            {
                viewPortWidth = repoWindow.position.size.x - BGSettingsEditor.Model.DatabaseLeftWidth - 14;
                viewPortHeight = repoWindow.SplitPaneHeight - 74;
            }
            else
            {
                if (table.ViewportSizeProvider != null)
                {
                    var size = table.ViewportSizeProvider();
                    viewPortWidth = size.x;
                    viewPortHeight = size.y;
                }
                else
                {
                    //this is probably not used and does not make sense anyway
                    viewPortWidth = window.position.width;
                    viewPortHeight = window.position.height;
                }
            }
            if (table.FilterEnabled) viewPortHeight -= 50;

            //viewport
            var data = table.Provider();
            viewPort.Reset(GetRowHeight(table.Meta.Id), viewPortWidth, viewPortHeight, columns, pinnedColumns, data.Count);

            if (BGEditorUtility.EventIsLayout)
            {
                scrollableVisibleColumns.Clear();
                var count = Math.Min(viewPort.toColumn, columns.Count) - viewPort.fromColumn;
                if (count > 0) scrollableVisibleColumns.AddRange(columns.GetRange(viewPort.fromColumn, count));
            }

            tableScrollPos = dataScrollView.Position;
            if (BGEditorUtility.EventIsLayout) tableScrollPosAtLayout = tableScrollPos;

            BGEditorUtility.Vertical(() =>
            {
                //----------column headers
                ShowHeaders();

                //data
                table.BeforeShowData();
                ShowTheData(data, viewPort.viewPortWidth, viewPortWidth, viewPortHeight);
                table.AfterShowData();

                if (pinnedColumns.Count > 0 && BGEditorUtility.EventIsRepaint)
                {
                    var position = new Rect(lastPinnedHeader.xMax, lastPinnedHeader.y, SplitTexture.width, viewPortHeight + 26);
                    GUI.DrawTextureWithTexCoords(position, SplitTexture, new Rect(0, 0, 1, 1));
                }
            }, BGEditorUtility.GetOptions(viewPortWidth, viewPortHeight + BGEditorUtility.MinRowHeight));

            //hacking again
            if (BGEditorUtility.EventIsRepaint && tableScrollPosAtLayout != tableScrollPos) window.Repaint();
        }

        //================================================================================================
        //      HEADERS
        //================================================================================================
        private void ShowHeaders()
        {
            if (pinnedColumns.Count > 0)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.BeginVertical();
                EditorGUILayout.BeginHorizontal();
                ShowHeaders(0, pinnedColumns, false, false);
                lastPinnedHeader = GUILayoutUtility.GetLastRect();
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.BeginVertical();
            }

            GUILayout.BeginScrollView(new Vector2(tableScrollPos.x, 0), GUIStyle.none, GUIStyle.none, GUILayout.Height(22));
            BGEditorUtility.Horizontal(() =>
            {
                if (viewPort.spaceLeft > 0) GUILayout.Space(viewPort.spaceLeft);
                ShowHeaders(pinnedColumns.Count + viewPort.fromColumn, scrollableVisibleColumns, true, pinnedColumns.Count > 0);
            });
            GUILayout.EndScrollView();

            if (pinnedColumns.Count > 0)
            {
                EditorGUILayout.EndVertical();
                GUILayout.FlexibleSpace();
                EditorGUILayout.EndHorizontal();
            }
        }

        private void ShowHeaders(int startIndex, List<BGTableEntitiesColumn> cols, bool isScroll, bool skipHeightResizer)
        {
            TempRects.Clear();
            //headers
            var headerClicked = -1;
            for (var i = 0; i < cols.Count; i++)
            {
                var trueIndex = i + startIndex;
                if (ColumnHeaderGui(cols[i], trueIndex, isScroll)) headerClicked = trueIndex;
            }

            //remove shift when horizontal scrollbar is visible
            if (isScroll) GUILayout.Space(20);
            // GUILayoutUtility.GetRect(20, BGEditorUtility.MinRowHeight);

            //resizer
            var resizerConsumedEvent = false;
            if (!skipHeightResizer)
            {
                heightResizer.Start(GetRowHeight(table.Meta.Id));
                //resize height
                if (TempRects.Count > 0)
                {
                    var forceMouseDown = Event.current.type == EventType.MouseDown;
                    var firstRect = new Rect(TempRects[0]);
                    var lastRect = new Rect(TempRects[TempRects.Count - 1]);
                    resizerConsumedEvent = heightResizer.Process(AdjustRowHeight,
                        new Rect(firstRect.x, firstRect.y, lastRect.xMax - firstRect.x, lastRect.yMax - firstRect.y), forceMouseDown);
                }
            }

            for (var i = 0; i < cols.Count; i++)
            {
                var trueIndex = i + startIndex;
                var column = GetColumn(trueIndex).column;
                if (column.IsHidden != null && column.IsHidden()) continue;

                if (column.IsServiceColumn || column.SetWidth == null) continue;

                //resize width
                resizerConsumedEvent = widthResizer.Process(column, TempRects[i]) || resizerConsumedEvent;
            }

            if (headerClicked >= 0 && !resizerConsumedEvent) table.OnHeaderClick(headerClicked);

            TempRects.Clear();
        }

        private bool ColumnHeaderGui(BGTableEntitiesColumn tableColumn, int index, bool isScroll)
        {
            var result = false;
            var column = tableColumn.column;
            var context = tableColumn.context;
            if (column.IsHidden != null && column.IsHidden()) TempRects.Add(new Rect());
            else
            {
                var columnWidth = column.Width;

                context.ColumnIndex = index;
                context.ColumnsCount = ColumnCount;
                //this data is for data cells!!!! do not change
                if (Math.Abs(context.Width - columnWidth) > 0.1) context.Set(columnWidth, context.Height);

                if (columnWidth > 0)
                {
                    //show column header
                    var content = new GUIContent(BGTableView<BGEntity>.GetHeader(column.Name, columnWidth), column.Tooltip?.Invoke());
                    GUILayout.Label(content, GetTableHeaderStyle(index), BGEditorUtility.GetOptions(columnWidth, 22 /*BGEditorUtility.MinRowHeight*/));

                    var lastRect = GUILayoutUtility.GetLastRect();
                    if (!isScroll && BGEditorUtility.EventIsRepaint)
                    {
                        var pinnedTexture = BGBinaryResources.BGPinned.Texture;
                        GUI.DrawTexture(new Rect(lastRect.x + 2, lastRect.y + 2, pinnedTexture.width, pinnedTexture.height), pinnedTexture);
                    }

                    table.OnHeaderDraw(index, lastRect);
                    column.OnHeaderDraw?.Invoke(lastRect);

                    if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition)) result = true;
                }

                TempRects.Add(GUILayoutUtility.GetLastRect());
            }

            return result;
        }

        //================================================================================================
        //      DATA
        //================================================================================================
        private void ShowTheData(List<BGEntity> data, float viewPortWidth, float totalWidth, float viewPortHeight)
        {
            if (BGEditorUtility.EventIsLayout)
            {
                foreach (var column in pinnedColumns) column.Reset();
                foreach (var column in scrollableVisibleColumns) column.Reset();
                
            }
            
            if (pinnedColumns.Count > 0)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.BeginVertical(GUILayout.Width(PinnedColumnsWidth));
                var pinnedScroll = EditorGUILayout.BeginScrollView(new Vector2(0, tableScrollPos.y), GUIStyle.none, GUIStyle.none, GUILayout.Width(PinnedColumnsWidth));
                if (BGEditorUtility.EventIsLayout && Math.Abs(pinnedScroll.y - tableScrollPos.y) > 0.1f)
                {
                    tableScrollPos = new Vector2(tableScrollPos.x, pinnedScroll.y);
                    dataScrollView.Position = new Vector2(dataScrollView.Position.x, tableScrollPos.y);
                }

                ShowData(data, pinnedColumns, false);
                GUILayout.Space(20);
                EditorGUILayout.EndScrollView();
                EditorGUILayout.EndVertical();
                EditorGUILayout.BeginVertical();
            }

            if (totalWidth > viewPort.pinnedWidth + 20)
            {
                dataScrollView.Gui(() =>
                {
                    ShowData(data, scrollableVisibleColumns, true);
                    BGEntityNavigation.ProcessEffect(BGEntityNavigation.EffectOrigin.TableRelation);
                }, false, false, BGEditorUtility.GetOptions(viewPortWidth, viewPortHeight));
            }

            if (pinnedColumns.Count > 0)
            {
                EditorGUILayout.EndVertical();
                GUILayout.FlexibleSpace();
                EditorGUILayout.EndHorizontal();
            }
        }

        private void ShowData(List<BGEntity> data, List<BGTableEntitiesColumn> cols, bool addHorizontalSpaces)
        {
            if (viewPort.spaceTop > 0) SpaceVertical(viewPort.totalWidth, viewPort.spaceTop);
            if (table.VerticalTab)
                BGEditorUtility.Horizontal(() =>
                {
                    if (addHorizontalSpaces && viewPort.spaceLeft > 0) GUILayout.Space(viewPort.spaceLeft);
                    ShowVerticalData(data, cols);
                    if (addHorizontalSpaces && viewPort.spaceRight > 0) GUILayout.Space(viewPort.spaceRight);
                    else GUILayout.FlexibleSpace();
                });
            else ShowHorizontalData(data, cols, addHorizontalSpaces);

            if (viewPort.spaceBottom > 0) SpaceVertical(viewPort.totalWidth, viewPort.spaceBottom);


            foreach (var col in cols)
            {
                var column = col.column;
                if (column.OnComplete == null) continue;
                if (column.IsHidden != null && column.IsHidden()) continue;
                column.OnComplete();
            }
        }

        private void ShowVerticalData(List<BGEntity> data, List<BGTableEntitiesColumn> cols)
        {
            for (var i = 0; i < cols.Count; i++)
            {
                var col = cols[i];
                var column = col.column;
                if (column.IsHidden != null && column.IsHidden()) continue;

                BGEditorUtility.Vertical(() =>
                {
                    for (var row = viewPort.fromRow; row < data.Count && row < viewPort.toRow; row++)
                    {
                        var entity = data[row];
                        table.EntityStarted(entity);
                        BGEditorUtility.Horizontal(() => col.Show(entity));
                        table.EntityFinished(entity);
                    }
                }, col.context.Options);
            }
        }

        private void ShowHorizontalData(List<BGEntity> data, List<BGTableEntitiesColumn> cols, bool addHorizontalSpaces)
        {
            for (var row = viewPort.fromRow; row < data.Count && row < viewPort.toRow; row++)
            {
                var entity = data[row];
                table.EntityStarted(entity);
                BGEditorUtility.Horizontal(() =>
                {
                    if (addHorizontalSpaces && viewPort.spaceLeft > 0) GUILayout.Space(viewPort.spaceLeft);
                    for (var i = 0; i < cols.Count; i++)
                    {
                        var col = cols[i];
                        var column = col.column;
                        if (column.IsHidden != null && column.IsHidden()) continue;

                        col.Show(entity);
                    }

                    if (addHorizontalSpaces)
                    {
                        if (viewPort.spaceRight > 0) GUILayout.Space(viewPort.spaceRight);
                        else GUILayout.FlexibleSpace();
                    }
                });
                table.EntityFinished(entity);
            }
        }

        //================================================================================================
        //      Methods
        //================================================================================================
        private static void SpaceVertical(float width, float height)
        {
            var rect = GUILayoutUtility.GetRect(width, height, BGEditorUtility.GetOptions(width, height));
            if (!BGEditorUtility.EventIsRepaint) return;
            GUI.DrawTexture(rect, BGStyle.GuiSkin == BGGuiSkin.Dark ? Texture2D.blackTexture : Texture2D.whiteTexture, ScaleMode.StretchToFill);
        }

        public void SetOffset(int rows) => dataScrollView.Position = new Vector2(0, GetRowHeight(table.Meta.Id) * rows);

        private GUIStyle GetTableHeaderStyle(int index)
        {
            if (table.FilterEnabled) return GetTableHeaderStyleInternal(index);

            return table.Sorter.GetTableHeaderStyle(GetColumn(index).column) ?? GetTableHeaderStyleInternal(index);
        }


        private GUIStyle GetTableHeaderStyleInternal(int index)
        {
            return index == columns.Count - 1 ? BGStyle.CellHeader : BGStyle.CellHeaderLTB;
        }

        internal static float GetRowHeight(BGId metaId) => BGTableViewHeightResizer.ClampedHeight(BGSettingsEditor.Model.GetRowHeight(metaId));

        public void Clear() => columns.Clear();

        public void Rebuild()
        {
            Clear();

            var list = new BGColumnsProvider(table, table.ColumnProvider).GetColumns();
            table.SettingsGui.ColumnOrder.Sort(list);
            foreach (var column in list)
            {
                Add(column);
                if (column.column is BGFieldColumnI) continue;
                column.column.AddGui((entity, context) => table.rowHighLighter.FieldPostProcess(entity, context, column.column));
            }

            AddingColumnsFinished();
        }

        private void AddingColumnsFinished()
        {
            pinnedColumns.Clear();
            for (var i = columns.Count - 1; i >= 0; i--)
            {
                var column = columns[i];
                if (IsPinned(column))
                {
                    columns.RemoveAt(i);
                    pinnedColumns.Add(column);
                }
            }

            if (pinnedColumns.Count > 1)
            {
                table.SettingsGui.ColumnOrder.Sort(pinnedColumns);
                /*
                pinnedColumns.Sort((c1, c2) =>
                {
                    var id1 = BGEntityColumnOrder.GetColumnId(table.Meta, c1.column).ToString();
                    var id2 = BGEntityColumnOrder.GetColumnId(table.Meta, c2.column).ToString();
                    return pinnedList.IndexOf(id1).CompareTo(pinnedList.IndexOf(id2));
                });
            */
            }
        }

        private bool IsPinned(BGTableEntitiesColumn column)
        {
            if (pinnedList == null || pinnedList.Count == 0) return false;
            if (column.column.IsHidden?.Invoke() ?? false) return false;
            // string idStr;
            // if (column.column is BGFieldColumnI fc) idStr = fc.Field.Id.ToString();
            // else idStr = BGEntityColumnOrder.GetColumnId(table.Meta, column.column).ToString();
            var idStr = column.ColumnId;
            for (var i = 0; i < pinnedList.Count; i++)
            {
                var pinnedId = pinnedList[i];
                if (pinnedId == idStr) return true;
            }

            return false;
        }

        private void AdjustRowHeight(float height)
        {
            foreach (var context in pinnedColumns) context.context.Set(context.context.Width, height);
            foreach (var context in columns) context.context.Set(context.context.Width, height);
            BGSettingsEditor.Model.SetRowHeight(table.Meta.Id, height);
        }


        //==============================================================================================
        //              Columns
        //==============================================================================================

        public int ColumnCount => pinnedColumns.Count + columns.Count;

        private int PinnedColumnsWidth
        {
            get
            {
                var result = 0;
                foreach (var column in pinnedColumns) result += (int)column.column.GetWidth();
                return result;
            }
        }

        public bool HasColumnWithDeletedField
        {
            get
            {
                foreach (var column in columns)
                {
                    if (column.column is BGColumnField fieldColumn && fieldColumn.Field?.IsDeleted == true) return true;
                }
                foreach (var column in pinnedColumns)
                {
                    if (column.column is BGColumnField fieldColumn && fieldColumn.Field?.IsDeleted == true) return true;
                }

                return false;
            }
        }

        public BGTableEntitiesColumn GetColumn(int index)
        {
            if (pinnedColumns.Count > index) return pinnedColumns[index];
            return columns[index - pinnedColumns.Count];
        }

        public BGTableEntitiesColumn Add(BGTableEntitiesColumn column)
        {
            // var result = new BGTableEntitiesColumn(table.Meta, column);
            columns.Add(column);
            return column;
        }

        public void Delete(int index)
        {
            if (pinnedColumns.Count > index) pinnedColumns.RemoveAt(index);
            else columns.RemoveAt(index - pinnedColumns.Count);
        }

        public void ResetHeight()
        {
            tableScrollPos = new Vector2(tableScrollPos.x, 0);
            dataScrollView.Position = tableScrollPos;
        }
    }
}