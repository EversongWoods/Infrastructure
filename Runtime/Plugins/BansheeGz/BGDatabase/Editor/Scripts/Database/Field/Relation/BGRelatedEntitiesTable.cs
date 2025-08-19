/*
<copyright file="BGRelatedEntitiesTable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGRelatedEntitiesTable : BGTableView<BGEntity>
    {
        public Action OnClear;
        private readonly List<BGEntity> value = new List<BGEntity>();

        // private readonly BGFieldRelationMultiple relation;
        // private readonly BGEntity entity;
        private readonly Func<List<BGEntity>> getter;
        private readonly Action<List<BGEntity>> setter;
        private readonly BGEntityViewContext entityViewContext;

        public bool IncludeMetaName;

        public Func<int> getWidth;
        public Func<BGEntity, bool> RightClickInterceptor;

        private readonly BGTableSelectionByIndex selection;

        public BGRelatedEntitiesTable(Func<List<BGEntity>> getter, Action<List<BGEntity>> setter, Func<int> getWidthTemp, BGEntityViewContext entityViewContext) : base(null, null)
        {
            this.getter = getter;
            this.setter = setter;
            this.entityViewContext = entityViewContext;
            getWidth = getWidthTemp;
            UseScrollView = true;
            Provider = () =>
            {
                value.Clear();
                var related = getter();
                if (related != null && related.Count > 0) value.AddRange(related);
                return value;
            };
            selection = new BGTableSelectionByIndex(this);

            Add(new Column("Included Entities")
            {
                Gui = (e, context) =>
                {
                    //pass current row # to the selection in the first column
                    selection.CurrentRow = CurrentRow;

                    GUILayout.Label((IncludeMetaName ? e.MetaName + '.' : "") + BGEditorUtility.GetEntityName(e), BGStyle.CellLB, context.Options);
                    var lastRect = context.LastRect;
                    if (selection.IsSelected(e)) GUI.DrawTextureWithTexCoords(context.LastRect, BGTableEntityRowHighlighter.SelectedTexture, new Rect(0, 0, 1, 1));
                    if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition))
                    {
                        if (RightClickInterceptor?.Invoke(e) ?? false) return;
                        
                        var list = Provider();
                        if (CurrentRow < 0 || CurrentRow >= list.Count) return;

                        list.RemoveAt(CurrentRow);
                        selection.RemoveAt(CurrentRow);
                        setter(list);
                        // entityViewContext.SetLastUpdatedFieldId(relation.Id);
                        BGEditorUtility.ExitGui();
                    }
                },
                GetWidth = () => getWidth() - BGEditorUtility.MinRowHeight * 3.3f
            });
            Add(new MoveColumnUp(this));
            Add(new MoveColumnDown(this));
            Add(new SelectColumn(this));

            Provider();
        }

        public override void Gui()
        {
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
            protected readonly BGRelatedEntitiesTable table;
            protected readonly bool last;

            public MoveColumn(string header, BGRelatedEntitiesTable table, bool last) : base(header)
            {
                this.table = table;
                this.last = last;

                UseGuiMethod = true;
                GetWidth = () => BGEditorUtility.MinRowHeight;
            }

            public override void OnGui(BGEntity row, BGFieldViewContext context)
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

            public abstract bool Enabled(List<BGEntity> entities);
            protected abstract int To { get; }
            protected abstract GUIStyle Style { get; }
        }

        private class MoveColumnUp : MoveColumn
        {
            public MoveColumnUp(BGRelatedEntitiesTable table) : base("↑", table, false)
            {
            }

            protected override GUIStyle Style => BGStyle.ButtonMoveUp;

            public override bool Enabled(List<BGEntity> list) => table.CurrentRow >= 1 && table.CurrentRow < list.Count;

            protected override int To => table.CurrentRow - 1;
        }

        private class MoveColumnDown : MoveColumn
        {
            public MoveColumnDown(BGRelatedEntitiesTable table) : base("↓", table, false)
            {
            }

            protected override GUIStyle Style => BGStyle.ButtonMoveDown;

            public override bool Enabled(List<BGEntity> list) => table.CurrentRow >= 0 && table.CurrentRow < list.Count - 1;

            protected override int To => table.CurrentRow + 1;
        }

        private class SelectColumn : Column
        {
            private readonly BGRelatedEntitiesTable table;

            public SelectColumn(BGRelatedEntitiesTable table) : base("S")
            {
                this.table = table;
                GetWidth = () => BGEditorUtility.MinRowHeight;
                UseGuiMethod = true;
                IsServiceColumn = true;
                Tooltip = () => "Click or Click-And-Drag over this column to select/deselect rows ";
            }

            public override void OnGui(BGEntity row, BGFieldViewContext context) => table.selection.ColumnGui(row, context, true);
        }

        private class BGTableSelectionByIndex : BGTableSelection
        {
            private readonly BGRelatedEntitiesTable table;
            private readonly BitArray selected;
            public bool InsideTableGui = false;
            public int CurrentRow;

            public BGTableSelectionByIndex(BGRelatedEntitiesTable table)
            {
                this.table = table;
                selected = new BitArray(table.Provider()?.Count ?? 0);
            }

            public override int Count
            {
                get
                {
                    var count = 0;
                    for (var i = 0; i < selected.Count; i++)
                    {
                        if (selected.Get(i)) count++;
                    }

                    return count;
                }
            }

            public override void Clear() => selected.Length = 0;

            public override bool Add(BGObject obj)
            {
                CheckInsideTableGui();
                selected.Set(CurrentRow, true);
                return true;
            }

            public override bool Remove(BGObject obj)
            {
                CheckInsideTableGui();
                selected.Set(CurrentRow, false);
                return true;
            }

            public override bool IsSelected(BGObject obj)
            {
                CheckInsideTableGui();
                return selected.Get(CurrentRow);
            }

            private void CheckInsideTableGui()
            {
                if (!InsideTableGui) throw new Exception("incorrect BGTableSelectionByIndex usage- not inside table gui");
            }

            public void Comply()
            {
                var values = table.Provider();
                if (values == null) return;
                if (values.Count > selected.Count) selected.Length = values.Count;
            }

            public void RemoveAt(int currentRow)
            {
                for (var i = currentRow; i < selected.Count - 1; i++) selected[i] = selected[i + 1];
                selected.Length -= 1;
            }

            public void Swap(int i1, int i2) => (selected[i1], selected[i2]) = (selected[i2], selected[i1]);

            public bool Get(int i) => selected[i];

            public void DeselectAll()
            {
                for (var i = 0; i < selected.Count; i++) selected[i] = false;
            }
        }
    }
}