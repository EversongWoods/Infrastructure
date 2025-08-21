/*
<copyright file="BGRuntimeFieldManagerRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldRelationMultipleContract))]
    public class BGRuntimeFieldManagerRelationMultiple : BGRuntimeFieldManagerWithButton
    {
        protected override string GetButtonText(BGFieldCellContext context)
        {
            var val = (IList)GetValue(context);
            return val == null || val.Count == 0 ? "[None]" : val.Count + " objects";
        }

        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var onlySelected = false;
            var field = (BGFieldRelationMultipleContract) cellPointer.Field;

            var pager = new BGRuntimePager(() => field.RelatedMeta.CountEntities);
            var table = new BGRuntimeFieldManagerRelationSingle.BGBasicEntityTable(field.RelatedMeta, context)
            {
                Provider = () =>
                {
                    var list = field[cellPointer.Entity.Index];
                    var set = list == null ? new HashSet<BGEntity>() : new HashSet<BGEntity>(list);
                    var entities = field.RelatedMeta.FindEntities(entity => !onlySelected || set.Contains(entity));
                    pager.Filter(entities);
                    return entities;
                }
            };
            var columnSelected = new TableColumnSelected(entity =>
            {
                var list = field[cellPointer.Entity.Index];
                return list != null && list.Contains(entity);
            }, cellPointer.Entity.Index);
            columnSelected.OnSelect += table.FireEvent;
            table.Add(columnSelected, 0);
            table.OnSelect += entity =>
            {
                var list = field[cellPointer.Entity.Index];
                if (list == null || !list.Contains(entity))
                {
                    list = list ?? new List<BGEntity>();
                    list.Add(entity);
                }
                else list.Remove(entity);

                field[cellPointer.Entity.Index] = list;
            };

            BGRuntimeDatabaseEditor.Popup(600, 500, "Set value", () =>
            {
                BGRuntimeUtility.Horizontal(() =>
                {
                    var onlySelectedNew = GUILayout.Toggle(onlySelected, "Only included");
                    if (onlySelectedNew != onlySelected)
                    {
                        pager.Page = 0;
                        onlySelected = onlySelectedNew;
                    }

                    pager.Gui();
                    GUILayout.FlexibleSpace();
                });
                table.Gui();
                return false;
            });
        }

        public class TableColumnSelected : BGRuntimeTable<BGEntity>.TableColumn
        {
            public event Action<BGEntity> OnSelect;
            private readonly Func<BGEntity, bool> selected;
            private readonly int entityIndex;

            public override string Name => "S";
            public override float Width => BGRuntimeUtility.MinHeight;

            public TableColumnSelected(Func<BGEntity, bool> selected, int entityIndex)
            {
                this.selected = selected;
                this.entityIndex = entityIndex;
            }

            public override void Gui(BGEntity item, BGTableColumnContext columnContext)
            {
                var sel = selected(item);

                GUILayout.Label("", columnContext.last ? BGRuntimeStyle.Cell : BGRuntimeStyle.CellLB, columnContext.options);

                var lastRect = GUILayoutUtility.GetLastRect();
                if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition)) OnSelect?.Invoke(item);
                if (sel)
                {
                    GUI.DrawTexture(new Rect(lastRect) {height = BGRuntimeUtility.MinHeight, width = BGRuntimeUtility.MinHeight}, BGBinaryRuntimeResources.BGSelected.Texture);
                }
            }
        }
    }
}