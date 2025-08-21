using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    internal class BGFieldManagerBool2dWindow : EditorWindow
    {
        private static Texture2D onTexture;
        private static Texture2D OnTexture => BGEditorUtility.Texture1X1(ref onTexture, () => new Color(0, 1, 0, 0.2f));
        private static readonly GUILayoutOption[] ButtonsOptions = new[] { GUILayout.Width(BGEditorUtility.MinRowHeight - 4), GUILayout.Height(BGEditorUtility.MinRowHeight - 4) };
        private static bool regular;

        private BGFieldBool2d field;
        private BGEntity entity;
        private Bool2DTable table;
        private int cellWidth;
        private int cellHeight;
        private bool swapAxis;

        private static BGFieldManagerBool2dWindow window;

        public static void Refresh()
        {
            window?.InitTable();
            window?.Repaint();
        }

        public static void Open(BGFieldBool2d field, BGEntity entity)
        {
            regular = BGEditorPrefs.Array2DInRegularWindow;
            window = GetWindow<BGFieldManagerBool2dWindow>(!regular, "Bool[,] editor", true);
            if (regular) window.Show();
            else
            {
                var screenPoint = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
                window.ShowAsDropDown(new Rect(screenPoint.x, screenPoint.y, 2, 2), new Vector2(600, 500));
            }

            window.wantsMouseEnterLeaveWindow = true;
            window.field = field;
            window.swapAxis = field.SwapAxis;
            window.entity = entity;
            window.cellWidth = BGEditorPrefs.Array2DCellWidth;
            window.cellHeight = BGEditorPrefs.Array2DCellHeight;
            window.InitTable();
        }

        private void OnDestroy() => window = null;

        private void OnGUI()
        {
            try
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    if (field == null || entity == null || field.IsDeleted || entity.IsDeleted || field.SwapAxis != swapAxis)
                    {
                        BGEditorUtility.HelpBox("Please, reopen this window because the context was lost", MessageType.Error);
                        return;
                    }

                    var value = field[entity.Index];
                    var rows = value?.GetLength(field.SwapAxis ? 1 : 0) ?? 0;
                    var columns = value?.GetLength(field.SwapAxis ? 0 : 1) ?? 0;

                    BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                    {
                        BGEditorUtility.Label("Entity:");
                        BGEditorUtility.Label(BGEditorUtility.GetEntityName(entity));

                        GUILayout.FlexibleSpace();

                        if (BGEditorUtility.Button(new GUIContent("Switch to " + (regular ? "dropdown" : "regular"),
                                "Switch window from regular to dropdown and vice versa"))) CloseAndSwitchTo(!regular, () => Open(field, entity));
                    });
                    BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                    {
                        if (field.SwapAxis)
                        {
                            ShowColumns(rows, columns);
                            ShowRows(rows, columns);
                        }
                        else
                        {
                            ShowRows(rows, columns);
                            ShowColumns(rows, columns);
                        }

                        BGEditorUtility.Label("Width:");
                        var newWidth = EditorGUILayout.IntSlider(cellWidth, BGEditorUtility.MinRowHeight, 200);
                        if (newWidth != cellWidth)
                        {
                            BGEditorPrefs.Array2DCellWidth = newWidth;
                            cellWidth = newWidth;
                            InitTable();
                            GUIUtility.ExitGUI();
                        }

                        BGEditorUtility.Label("Height:");
                        var newHeight = EditorGUILayout.IntSlider(cellHeight, BGEditorUtility.MinRowHeight, 200);
                        if (newHeight != cellHeight)
                        {
                            BGEditorPrefs.Array2DCellHeight = newHeight;
                            cellHeight = newHeight;
                            InitTable();
                            GUIUtility.ExitGUI();
                        }

                        GUILayout.FlexibleSpace();
                    });
                    if (rows == 0 || columns == 0)
                        BGEditorUtility.HelpBox("The value is empty for this entity. To assign a value, ensure that the number of rows and columns is greater than 0.", MessageType.Error);
                    else
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            //header + scrollview
                            var availableHeight = window.position.height - BGEditorUtility.MinRowHeight * 3;
                            BGEditorUtility.Vertical(() =>
                            {
                                GUILayout.Space(BGEditorUtility.MinRowHeight);
                                var options = new GUILayoutOption[] { GUILayout.Height(cellHeight), GUILayout.Width(BGEditorUtility.MinRowHeight) };
                                GUILayout.BeginScrollView(new Vector2(0, table.ScrollViewPosition.y), GUIStyle.none, GUIStyle.none,
                                    GUILayout.Width(BGEditorUtility.MinRowHeight));
                                for (var i = 0; i < rows; i++) GUILayout.Label(i.ToString(), BGStyle.CellHeaderLTB, options);
                                GUILayout.EndScrollView();
                            }, GUILayout.Width(BGEditorUtility.MinRowHeight), GUILayout.Height(availableHeight));
                            BGEditorUtility.Vertical(table.Gui);
                        }, GUILayout.Width(window.position.width));
                    }
                });
            }
            catch (ExitGUIException)
            {
                Repaint();
                throw;
            }
        }

        private void ShowColumns(int rows, int columns)
        {
            BGEditorUtility.Label("Cols(X):");
            if (GUILayout.Button("-", BGStyle.Editor_miniButton, ButtonsOptions)) Resize(rows, columns - 1);
            BGEditorUtility.IntFieldDelayed(columns, BGStyle.Editor_textField, newColumns => Resize(rows, newColumns), GUILayout.Width(40));
            if (GUILayout.Button("+", BGStyle.Editor_miniButton, ButtonsOptions)) Resize(rows, columns + 1);
        }

        private void ShowRows(int rows, int columns)
        {
            BGEditorUtility.Label("Rows(Y):");
            if (GUILayout.Button("-", BGStyle.Editor_miniButton, ButtonsOptions)) Resize(rows - 1, columns);
            BGEditorUtility.IntFieldDelayed(rows, BGStyle.Editor_textField, newRows => Resize(newRows, columns), GUILayout.Width(40));
            if (GUILayout.Button("+", BGStyle.Editor_miniButton, ButtonsOptions)) Resize(rows + 1, columns);
        }

        private void InitTable() => table = new Bool2DTable(this, field, entity, cellWidth, cellHeight);

        private void CloseAndSwitchTo(bool regular, Action action)
        {
            BGEditorPrefs.Array2DInRegularWindow = regular;
            Close();
            action();
        }

        private void Resize(int newRows, int newColumns)
        {
            newRows = Math.Max(0, newRows);
            newColumns = Math.Max(0, newColumns);

            var value = field[entity.Index];
            var rows = value?.GetLength(field.SwapAxis ? 1 : 0) ?? 0;
            var columns = value?.GetLength(field.SwapAxis ? 0 : 1) ?? 0;

            var newValue = field.SwapAxis ? new bool[newColumns, newRows] : new bool[newRows, newColumns];
            for (var i = 0; i < rows && i < newRows; i++)
            {
                for (var j = 0; j < columns && j < newColumns; j++)
                {
                    if (field.SwapAxis) newValue[j, i] = value[j, i];
                    else newValue[i, j] = value[i, j];
                }
            }

            field[entity.Index] = newValue;
            InitTable();
        }

        private class Bool2DTable : BGTableView<BoolRowModel>
        {
            private readonly List<BoolRowModel> rows;
            private readonly float height;
            internal bool? dragValue;

            protected override float RowHeight => height;

            public Bool2DTable(EditorWindow window, BGFieldBool2d field, BGEntity entity, int width, int height) : base(null, null)
            {
                this.height = height;
                var array = field[entity.Index];
                var rowsCount = array?.GetLength(field.SwapAxis ? 1 : 0) ?? 0;
                var columnsCount = array?.GetLength(field.SwapAxis ? 0 : 1) ?? 0;
                rows = new List<BoolRowModel>(rowsCount);
                for (var i = 0; i < rowsCount; i++)
                {
                    var row = new BoolRowModel(i)
                    {
                        columns = new bool[columnsCount]
                    };
                    rows.Add(row);
                    for (var j = 0; j < columnsCount; j++) row.columns[j] = field.SwapAxis ? array[j, i] : array[i, j];
                }

                Provider = () => rows;
                HeightProvider = () => (int)window.position.height;

                for (var i = 0; i < columnsCount; i++) Add(new BGBoolRowColumn(this, i, width, field, entity));
            }

            public override void Gui()
            {
                if (Event.current.type == EventType.MouseUp || Event.current.type == EventType.MouseLeaveWindow)
                {
                    dragValue = null;
                    GUIUtility.ExitGUI();
                }

                base.Gui();
            }
        }

        private class BGBoolRowColumn : BGTableView<BoolRowModel>.Column
        {
            private readonly int column;
            private readonly BGFieldBool2d field;
            private readonly BGEntity entity;
            private readonly Bool2DTable table;

            public BGBoolRowColumn(Bool2DTable table, int column, int width, BGFieldBool2d field, BGEntity entity) : base(column.ToString())
            {
                UseGuiMethod = true;
                this.field = field;
                this.entity = entity;
                this.column = column;
                this.table = table;
                GetWidth = () => width;
            }

            public override void OnGui(BoolRowModel row, BGFieldViewContext context)
            {
                GUILayout.Label("", context.Last ? BGStyle.Cell : BGStyle.CellLB, context.Options);

                var lastRect = GUILayoutUtility.GetLastRect();
                if (lastRect.Contains(Event.current.mousePosition))
                {
                    if (Event.current.type == EventType.MouseDown)
                    {
                        var newValue = !row.columns[column];
                        row.columns[column] = newValue;
                        SetNewValue(row, newValue);
                        table.dragValue = newValue;
                        BGRepoWindow.RepaintInstance();
                        GUIUtility.ExitGUI();
                    }

                    if (table.dragValue != null && row.columns[column] != table.dragValue.Value)
                    {
                        row.columns[column] = table.dragValue.Value;
                        SetNewValue(row, table.dragValue.Value);
                        BGRepoWindow.RepaintInstance();
                        GUIUtility.ExitGUI();
                    }
                }

                if (BGEditorUtility.EventIsRepaint && row.columns[column]) GUI.DrawTextureWithTexCoords(lastRect, OnTexture, new Rect(0, 0, 1, 1));
            }

            private void SetNewValue(BoolRowModel row, bool newValue)
            {
                var value = field[entity.Index];
                if (field.SwapAxis) value[column, row.Row] = newValue;
                else value[row.Row, column] = newValue;
                field[entity.Index] = value; // <- to fire event
            }
        }

        private class BoolRowModel
        {
            public int Row;
            public bool[] columns;

            public BoolRowModel(int row) => Row = row;
        }
    }
}