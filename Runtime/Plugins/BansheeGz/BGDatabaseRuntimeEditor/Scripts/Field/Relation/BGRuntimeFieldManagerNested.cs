/*
<copyright file="BGRuntimeFieldManagerNested.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldNestedContract))]
    public class BGRuntimeFieldManagerNested : BGRuntimeFieldManagerWithButton
    {
        protected override string GetButtonText(BGFieldCellContext context)
        {
            var val = (IList)GetValue(context);
            return val == null || val.Count == 0 ? "[None]" : val.Count + " objects";
        }

        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) 
        {
            var nestedTable = new NestedTable((BGFieldNestedContract)cellPointer.Field, cellPointer.Entity.Index, context);
            BGRuntimeDatabaseEditor.Push(nestedTable.Gui);
        }

        private class NestedTable : BGRuntimeEntitiesTable
        {
            private readonly BGFieldNestedContract field;
            // private readonly int entityIndex;

            public NestedTable(BGFieldNestedContract field, int entityIndex, BGRuntimeTableContext cellContext) : base(cellContext.context)
            {
                Current = field.RelatedMeta;
                this.field = field;
                // this.entityIndex = entityIndex;
                provider.Add(new NestedFilter(field, entityIndex));
                for (var i = 0; i < columns.Count; i++)
                {
                    var column = columns[i];
                    if (!(column is FieldColumn)) continue;
                    var fieldColumn = (FieldColumn) column;
                    if (!Equals(fieldColumn.Field, field.OwnerRelation)) continue;
                    columns.RemoveAt(i);
                    break;
                }

                OnAdd = () =>
                {
                    if (Current == null) return;
                    ((BGMetaNestedContract) Current).NewEntity(field.Meta.GetEntity(entityIndex));
                };
            }

            // protected override int RowHeight => (int) context.guiCustomization.GetPopupStyle(BGRuntimeStyle.Cell).CalcSize(new GUIContent("Ty")).y;

            protected override void TopLeftButton()
            {
                if (GUILayout.Button("<< " + field.Meta.Name, context.guiCustomization.GetToolbarStyle(BGRuntimeStyle.Button), GUILayout.Width(TopLeftButtonWidth)))
                {
                    BGRuntimeDatabaseEditor.Pop();
                }
            }
        }

        private class NestedFilter : BGRuntimeEntityFilterI
        {
            public event Action OnChange;

            private readonly BGFieldNestedContract field;
            private readonly int entityIndex;
            public bool RequireSortedList => false;

            public NestedFilter(BGFieldNestedContract field, int entityIndex)
            {
                this.field = field;
                this.entityIndex = entityIndex;
            }

            public void Filter(List<BGEntity> list)
            {
                var val = field[entityIndex];
                var set = val == null ? new HashSet<BGEntity>() : new HashSet<BGEntity>(val);
                list.RemoveAll(entity => !set.Contains(entity));
            }
        }
    }
}