/*
<copyright file="BGEnumTableIncluded.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEnumTableIncluded<T> : BGTableView<Enum> where T : struct, IComparable, IConvertible, IFormattable
    {
        public Action OnClear;
        public Func<int> getWidth;
        private readonly BGTableSelectionByIndex selection;
        private readonly BGFieldEnumListA<T> field;
        private readonly BGEntity entity;
        public BGEnumTableIncluded(BGFieldEnumListA<T> field, BGEntity entity) : base(null, null)
        {
            this.field = field;
            this.entity = entity;
            Provider = () => field[entity.Index];
            selection = new BGTableSelectionByIndex(() => Provider()?.Count ?? 0);

            Add(new Column("Included constants")
            {
                Gui = (e, context) =>
                {
                    //pass current row # to the selection in the first column
                    selection.CurrentRow = CurrentRow;

                    GUILayout.Label(e.ToString(), BGStyle.CellLB, context.Options);
                    var lastRect = context.LastRect;
                    if (selection.IsSelected(e)) GUI.DrawTextureWithTexCoords(context.LastRect, BGTableEntityRowHighlighter.SelectedTexture, new Rect(0, 0, 1, 1));
                    if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition))
                    {
                        var list = Provider();
                        if (CurrentRow < 0 || CurrentRow >= list.Count) return;

                        list.RemoveAt(CurrentRow);
                        selection.RemoveAt(CurrentRow);
                        setter(list);
                        BGEditorUtility.ExitGui();
                    }
                },
                GetWidth = () => getWidth == null ? 100 : getWidth() - BGEditorUtility.MinRowHeight * 3.3f
            });
            Add(new MoveColumnUp(this));
            Add(new MoveColumnDown(this));
            Add(new SelectColumn(selection));

            Provider();
        }

        private void setter(List<Enum> list) => field[entity.Index] = list;

        public override void Gui()
        {
            selection.Comply();
            
            //toolbar
            BGEditorUtility.Horizontal(() =>
            {
                var list = Provider();
                using (BGUsingEditor.DisableGUI(list == null || list.Count == 0))
                {
                    if (BGEditorUtility.Button(new GUIContent("Clear values", "Remove all rows from value and close the popup window")))
                    {
                        selection.Clear();
                        OnClear?.Invoke();
                        GUIUtility.ExitGUI();
                    }
                }

                GUILayout.FlexibleSpace();
                var selectionCount = selection.Count;
                GUILayout.Label(" Selected [" + selectionCount + "]", BGStyle.Editor_label);
                using (BGUsingEditor.DisableGUI(selectionCount == 0))
                {
                    if (GUILayout.Button(new GUIContent("", "Clear selection"), selectionCount == 0 ? BGStyle.ButtonClearFilter :BGStyle.ButtonClearFilterActive)) selection.DeselectAll();
                }

                using (BGUsingEditor.DisableGUI(selectionCount == 0 || selection.Get(0)))
                {
                    if (GUILayout.Button(new GUIContent("", "Move selected rows up"), BGStyle.ButtonMoveUp)) MoveSelectedUp();
                }

                using (BGUsingEditor.DisableGUI(selectionCount == 0 || list == null || list.Count == 1 || selection.Get(list.Count - 1)))
                {
                    if (GUILayout.Button(new GUIContent("", "Move selected rows down"), BGStyle.ButtonMoveDown)) MoveSelectedDown();
                }
            });
            
            selection.InsideTableGui = true;
            //row can be added externally
            selection.Comply();
            base.Gui();
            selection.InsideTableGui = false;
        }
        public void MoveSelectedUp()
        {
            var values = Provider();
            if (values == null || values.Count < 2) return;
            if (selection.Get(0)) return;
            for (var i = 1; i < values.Count; i++)
            {
                if (!selection.Get(i)) continue;
                //move up
                (values[i], values[i - 1]) = (values[i - 1], values[i]);
                selection.Swap(i - 1, i);
            }

            setter(values);
        }

        public void MoveSelectedDown()
        {
            var values = Provider();
            if (values == null || values.Count < 2) return;
            if (selection.Get(values.Count - 1)) return;
            for (var i = values.Count - 2; i >= 0; i--)
            {
                if (!selection.Get(i)) continue;
                //move up
                (values[i], values[i + 1]) = (values[i + 1], values[i]);
                selection.Swap(i + 1, i);
            }
            setter(values);
        }

        private abstract class MoveColumn : Column
        {
            protected readonly BGEnumTableIncluded<T> table;
            protected readonly bool last;

            public MoveColumn(string header, BGEnumTableIncluded<T> table, bool last) : base(header)
            {
                this.table = table;
                this.last = last;

                UseGuiMethod = true;
                GetWidth = () => BGEditorUtility.MinRowHeight;
            }

            public override void OnGui(Enum row, BGFieldViewContext context)
            {
                var list = table.Provider();
                GUILayout.Label("", last ? BGStyle.Cell : BGStyle.CellLB, context.Options);
                if (!Enabled(list)) return;
                if (!GUI.Button(GUILayoutUtility.GetLastRect(), "", Style)) return;

                (list[table.CurrentRow], list[To]) = (list[To], list[table.CurrentRow]);
                table.selection.Swap(table.CurrentRow, To);
                table.setter(list);
                BGEditorUtility.ExitGui();
            }

            public abstract bool Enabled(List<Enum> entities);
            protected abstract int To { get; }
            protected abstract GUIStyle Style { get; }
        }

        private class MoveColumnUp : MoveColumn
        {
            public MoveColumnUp(BGEnumTableIncluded<T> table) : base("↑", table, false)
            {
            }

            protected override GUIStyle Style => BGStyle.ButtonMoveUp;

            public override bool Enabled(List<Enum> list) => table.CurrentRow >= 1 && table.CurrentRow < list.Count;

            protected override int To => table.CurrentRow - 1;
        }

        private class MoveColumnDown : MoveColumn
        {
            public MoveColumnDown(BGEnumTableIncluded<T> table) : base("↓", table, false)
            {
            }

            protected override GUIStyle Style => BGStyle.ButtonMoveDown;

            public override bool Enabled(List<Enum> list) => table.CurrentRow >= 0 && table.CurrentRow < list.Count - 1;

            protected override int To => table.CurrentRow + 1;
        }

        private class SelectColumn : Column
        {
            private readonly BGTableSelectionByIndex selection;

            public SelectColumn(BGTableSelectionByIndex selection) : base("S")
            {
                this.selection = selection;
                GetWidth = () => BGEditorUtility.MinRowHeight;
                UseGuiMethod = true;
                IsServiceColumn = true;
                Tooltip = () => "Click or Click-And-Drag over this column to select/deselect rows ";
            }

            public override void OnGui(Enum row, BGFieldViewContext context) => selection.ColumnGui(row, context, true);
        }
    }
}