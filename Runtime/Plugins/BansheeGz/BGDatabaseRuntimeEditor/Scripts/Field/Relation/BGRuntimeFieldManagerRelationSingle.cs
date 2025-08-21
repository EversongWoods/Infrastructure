/*
<copyright file="BGRuntimeFieldManagerRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldRelationSingleContract))]
    public class BGRuntimeFieldManagerRelationSingle : BGRuntimeFieldManagerWithButton
    {
        protected override string GetButtonText(BGFieldCellContext context)
        {
            var val = (BGEntity)GetValue(context);
            return val == null ? "[None]" : (val.Name ?? "") + (" #" + val.Index);
        }

        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var field = (BGFieldRelationSingleContract)cellPointer.Field;
            var pager = new BGRuntimePager(() => field.RelatedMeta.CountEntities);

            var table = new BGBasicEntityTable(field.RelatedMeta, context)
            {
                Provider = () =>
                {
                    var entities = field.RelatedMeta.FindEntities(null);
                    pager.Filter(entities);
                    return entities;
                }
            };
            table.Add(new TableColumnSelected(entity => Equals(field[cellPointer.Entity.Index], entity), cellPointer.Entity.Index), 0);

            var closeRequest = false;
            table.OnSelect += entity =>
            {
                closeRequest = true;
                field[cellPointer.Entity.Index] = entity;
            };
            BGRuntimeDatabaseEditor.Popup(600, 520, "Set value", () =>
            {
                BGRuntimeUtility.Horizontal(() =>
                {
                    if (GUILayout.Button("Clear value", context.context.guiCustomization.GetToolbarStyle(BGRuntimeStyle.Button)))
                    {
                        closeRequest = true;
                        field[cellPointer.Entity.Index] = null;
                    }
                    pager.Gui();
                    GUILayout.FlexibleSpace();
                });
                table.Gui();
                return closeRequest;
            });
        }

        public class BGBasicEntityTable : BGRuntimeTable<BGEntity>
        {
            private readonly BGRuntimeTableContext context;
            public event Action<BGEntity> OnSelect;
            private readonly BGMetaEntity meta;

            public BGMetaEntity Meta => meta;

            public BGBasicEntityTable(BGMetaEntity meta, BGRuntimeTableContext context)
            {
                this.meta = meta;
                this.context = context;
                meta.ForEachField(field =>
                {
                    var column = new TableColumnDefault(field.Name, entity => field.ToString(entity.Index) ?? "", context);
                    column.OnSelect += FireEvent;
                    Add(column);
                });
            }

            protected override int RowHeight => BGRuntimeUtility.MinHeight + context.context.guiCustomization.popupFontSizeExtra;

            public void FireEvent(BGEntity entity)
            {
                OnSelect?.Invoke(entity);
            }
        }

        private class TableColumnDefault : BGRuntimeTable<BGEntity>.TableColumn
        {
            public event Action<BGEntity> OnSelect;
            private readonly string name;
            private readonly Func<BGEntity, string> valueGetter;
            private readonly BGRuntimeTableContext context;
            private float width = 100;

            public override string Name => name;
            public override float Width => width;

            public TableColumnDefault(string name, Func<BGEntity, string> valueGetter, BGRuntimeTableContext context)
            {
                this.name = name;
                this.valueGetter = valueGetter;
                this.context = context;
                SetWidth = f => width = Mathf.Max(20f, f);
            }

            public override void Gui(BGEntity item, BGTableColumnContext columnContext)
            {
                GUILayout.Label(valueGetter(item), context.GetPopupStyle(columnContext.last ? BGRuntimeStyle.Cell : BGRuntimeStyle.CellLB) , columnContext.options);
                if (Event.current.type == EventType.MouseDown)
                {
                    var rect = GUILayoutUtility.GetLastRect();
                    if (rect.Contains(Event.current.mousePosition))
                    {
                        OnSelect?.Invoke(item);
                        Event.current.Use();
                    }
                }
            }
        }

        public class TableColumnSelected : BGRuntimeTable<BGEntity>.TableColumn
        {
            public override string Name => "S";
            private readonly Func<BGEntity, bool> isSelected;
            private readonly int entityIndex;
            public override float Width => BGRuntimeUtility.MinHeight;

            public TableColumnSelected(Func<BGEntity, bool> isSelected, int entityIndex)
            {
                this.isSelected = isSelected;
                this.entityIndex = entityIndex;
            }

            public override void Gui(BGEntity item, BGTableColumnContext columnContext)
            {
                GUILayout.Label("", columnContext.last ? BGRuntimeStyle.Cell : BGRuntimeStyle.CellLB, columnContext.options);

                if (isSelected(item))
                {
                    var lastRect = GUILayoutUtility.GetLastRect();
                    GUI.DrawTexture(new Rect(lastRect) {height = BGRuntimeUtility.MinHeight, width = BGRuntimeUtility.MinHeight}, BGBinaryRuntimeResources.BGSelected.Texture);
                }
            }
        }
    }
}