/*
<copyright file="BGReorderMetasTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGReorderMetasTable : BGTableView<BGMetaEntity>
    {
        internal readonly BGTableMetasSelection selection;
        internal readonly Action onChange;

        public BGReorderMetasTable(Action onChange) : base(null, () => BGRepo.I.FindMetas())
        {
            this.onChange = onChange;
            UseScrollView = true;
            selection = new BGTableMetasSelection(this);
            Add(new Column("#")
            {
                GetWidth = () => 40,
                Gui = (meta, context) => GUILayout.Label(""+meta.Index, BGStyle.CellLB, context.Options)
            });
            Add(new Column("Name")
            {
                GetWidth = () => 250,
                Gui = (meta, context) =>
                {
                    GUILayout.Label(meta.Name, BGStyle.CellLB, context.Options);
                    if (BGEditorUtility.EventIsLayout && selection.IsSelected(meta)) GUI.DrawTextureWithTexCoords(context.LastRect, BGTableEntityRowHighlighter.SelectedTexture, new Rect(0, 0, 1, 1));
                }
            });
            Add(new MoveColumnUp(this));
            Add(new MoveColumnDown(this));
            Add(new SelectColumn(this));
        }

        public override void Gui()
        {
            //toolbar
            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            {
                var list = Provider();

                GUILayout.FlexibleSpace();
                var selectionCount = selection.Count;
                GUILayout.Label(" Selected [" + selectionCount + "]", BGStyle.Editor_label);
                using (BGUsingEditor.DisableGUI(selectionCount == 0))
                {
                    if (GUILayout.Button(new GUIContent("", "Clear selection"), selectionCount == 0 ? BGStyle.ButtonClearFilter : BGStyle.ButtonClearFilterActive)) selection.Clear();
                }

                using (BGUsingEditor.DisableGUI(selectionCount == 0 || list.Count == 0 || selection.IsSelected(list[0])))
                {
                    if (GUILayout.Button(new GUIContent("", "Move selected rows up"), BGStyle.ButtonMoveUp)) MoveSelectedUp();
                }

                using (BGUsingEditor.DisableGUI(selectionCount == 0 || list.Count == 0 || selection.IsSelected(list[list.Count - 1])))
                {
                    if (GUILayout.Button(new GUIContent("", "Move selected rows down"), BGStyle.ButtonMoveDown)) MoveSelectedDown();
                }
            });


            selection.InsideTableGui = true;
            //row can be added externally
            // selection.Comply();
            base.Gui();
            selection.InsideTableGui = false;
        }

        public void MoveSelectedUp()
        {
            var values = Provider();
            if (values == null || values.Count < 2) return;
            if (selection.IsSelected(values[0])) return;
            for (var i = 1; i < values.Count; i++)
            {
                var meta = values[i];
                if (!selection.IsSelected(meta)) continue;
                //move up
                selection.Swap(i - 1, i);
            }
        }

        public void MoveSelectedDown()
        {
            var values = Provider();
            if (values == null || values.Count < 2) return;
            if (selection.IsSelected(values[values.Count - 1])) return;
            for (var i = values.Count - 2; i >= 0; i--)
            {
                var meta = values[i];
                if (!selection.IsSelected(meta)) continue;
                //move up
                selection.Swap(i + 1, i);
            }
        }


        internal class BGTableMetasSelection : BGTableSelection
        {
            private readonly BGReorderMetasTable table;
            public bool InsideTableGui = false;
            public int CurrentRow;

            public BGTableMetasSelection(BGReorderMetasTable table) => this.table = table;

            public void Swap(int i1, int i2)
            {
                BGRepo.I.SwapMetas(i1, i2);
                table.onChange();
            }
        }

        private abstract class MoveColumn : Column
        {
            protected readonly BGReorderMetasTable table;

            public MoveColumn(string header, BGReorderMetasTable table) : base(header)
            {
                this.table = table;

                UseGuiMethod = true;
                GetWidth = () => BGEditorUtility.MinRowHeight;
            }

            public override void OnGui(BGMetaEntity row, BGFieldViewContext context)
            {
                var list = table.Provider();
                GUILayout.Label("", BGStyle.CellLB, context.Options);
                if (!Enabled(list)) return;
                if (!GUI.Button(GUILayoutUtility.GetLastRect(), "", Style)) return;

                (list[table.CurrentRow], list[To]) = (list[To], list[table.CurrentRow]);
                table.selection.Swap(table.CurrentRow, To);
                BGEditorUtility.ExitGui();
            }

            public abstract bool Enabled(List<BGMetaEntity> entities);
            protected abstract int To { get; }
            protected abstract GUIStyle Style { get; }
        }

        private class MoveColumnUp : MoveColumn
        {
            public MoveColumnUp(BGReorderMetasTable table) : base("↑", table)
            {
            }

            protected override GUIStyle Style => BGStyle.ButtonMoveUp;

            public override bool Enabled(List<BGMetaEntity> list) => table.CurrentRow >= 1 && table.CurrentRow < list.Count;

            protected override int To => table.CurrentRow - 1;
        }

        private class MoveColumnDown : MoveColumn
        {
            public MoveColumnDown(BGReorderMetasTable table) : base("↓", table)
            {
            }

            protected override GUIStyle Style => BGStyle.ButtonMoveDown;

            public override bool Enabled(List<BGMetaEntity> list) => table.CurrentRow >= 0 && table.CurrentRow < list.Count - 1;

            protected override int To => table.CurrentRow + 1;
        }

        private class SelectColumn : Column
        {
            private readonly BGReorderMetasTable table;

            public SelectColumn(BGReorderMetasTable table) : base("S")
            {
                this.table = table;
                GetWidth = () => BGEditorUtility.MinRowHeight;
                UseGuiMethod = true;
                IsServiceColumn = true;
                Tooltip = () => "Click or Click-And-Drag over this column to select/deselect rows ";
            }

            public override void OnGui(BGMetaEntity row, BGFieldViewContext context) => table.selection.ColumnGui(row, context, true);
        }
    }
}