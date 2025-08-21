/*
<copyright file="BGEntityListTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityListTable : BGTableView<BGEntity>
    {
        public enum ColumnType{Field,Id, Index}
        private const float DefaultColumnWidth = 100;
        private readonly BGMetaEntity meta;
        private readonly BGEntityTableSorter sorter;
        public Action<BGEntity> OnSelect;
        private BGEntity selected;
        private static readonly BGEntityViewContext entityContext = new BGEntityViewContext(BGEntityViewContext.ModeEnum.Table, null);

        private float intWidth = 26;
        private float idWidth = 50;
        // private readonly float[] fieldWidth;
        public Action<Rect, BGEntity, BGField, ColumnType> FieldDecorator;

        public BGEntity Selected
        {
            get => selected;
            set
            {
                selected = value;
                OnSelect?.Invoke(value);
            }
        }

        private static Texture2D currentHighlightTexture;

        private static Texture2D CurrentHighlightTexture => BGEditorUtility.Texture1X1(ref currentHighlightTexture, () =>
        {
            switch (BGStyle.GuiSkin)
            {
                case BGGuiSkin.Light:
                    return new Color(0, 0, 1, 0.1f);
                case BGGuiSkin.Dark:
                    return new Color(1, 1, 1, 0.2f);
                default:
                    throw new ArgumentOutOfRangeException("BGStyle.GuiSkin");
            }
        });

        public BGEntityTableSorter Sorter => sorter;

        public BGEntityListTable(BGMetaEntity meta, bool addId = false) : base(null, null)
        {
            this.meta = meta;
            UseScrollView = true;
            // fieldWidth = new float[meta.CountFields];
            // for (var i = 0; i < fieldWidth.Length; i++) fieldWidth[i] = DefaultColumnWidth;

            sorter = new BGEntityTableSorter(meta);

            //columns
            Add(new Column("#")
            {
                GetWidth = () => intWidth,
                SetWidth = w => intWidth = w,
                // IsServiceColumn = true,
                Gui = (entity, context) =>
                {
                    using (BGUsingEditor.DisableGUI(true))
                    {
                        GUILayout.Label("" + entity.Index, BGStyle.CellLB, context.Options);
                    }
                    Decorate(this, context.LastRect, entity, null, ColumnType.Index);
                }
            });
            if (addId)
            {
                Add(new Column("Id")
                {
                    GetWidth = () => idWidth,
                    SetWidth = w => idWidth = w,
                    // IsServiceColumn = true,
                    Gui = (entity, context) =>
                    {
                        using (BGUsingEditor.DisableGUI(true))
                        {
                            GUILayout.Label("" + entity.Id, BGStyle.CellLB, context.Options);
                        }

                        Decorate(this, context.LastRect, entity, null, ColumnType.Id);
                    }
                });
            }
            
            meta.ForEachField(field =>
            {
                var editor = BGFieldManagerA.GetManager(field.GetType(), true);
                if (editor == null)
                {
                    Debug.Log(BGUtil.Format("Unable to find field editor for $ field type: field name is $", field.GetType(), field.Name));
                    return;
                }

                Add(new TableListFieldColumn(this, field, editor));
            });
        }

        private static void Decorate(BGEntityListTable table, Rect lastRect, BGEntity entity, BGField field, ColumnType columnType)
        {
            if (table.Selected != null && Equals(table.Selected, entity) && BGEditorUtility.EventIsRepaint) GUI.DrawTexture(lastRect, CurrentHighlightTexture);
            if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition)) table.Selected = entity;
            table.FieldDecorator?.Invoke(lastRect, entity, field, columnType);
        }

        protected override void OnHeaderClick(int index)
        {
            if (!sorter.OnHeaderClick(GetColumn(index))) return;
            //sort column changed
            Reset();
            BGEditorUtility.ExitGui();
        }

        protected override GUIStyle GetTableHeaderStyle(int index) => sorter.GetTableHeaderStyle(GetColumn(index)) ?? base.GetTableHeaderStyle(index);

        private class TableListFieldColumn : Column
        {
            private readonly BGEntityListTable table;
            private readonly BGField field;
            private readonly BGFieldManagerA editor;
            private float width;

            public TableListFieldColumn(BGEntityListTable table, BGField field, BGFieldManagerA editor) : base(field.Name)
            {
                this.table = table;
                this.field = field;
                this.editor = editor;
                width = BGSettingsEditor.Model.GetColumnWidth(field.MetaId, field.Id);
                GetWidth = () => width;
                SetWidth = w =>
                {
                    width = w;
                    BGSettingsEditor.Model.SetColumnWidth(field.MetaId, field.Id, w);
                };
                UseGuiMethod = true;
            }

            public override void OnGui(BGEntity row, BGFieldViewContext context)
            {
                using (BGUsingEditor.DisableGUI(true))
                {
                    if (editor is BGFieldManagerInlinedI) GUILayout.Label(field.ToString(row.Index), BGStyle.CellLB, context.Options);
                    else editor.Edit(entityContext, field, row, context);
                }

                Decorate(table, context.LastRect, row, field, ColumnType.Field);
            }
        }
    }
}