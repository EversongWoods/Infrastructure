/*
<copyright file="BGEntityTableSorter.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityTableSorter : IDisposable
    {
        public event Action SortChanged;
        public event Action SortFieldValueChanged;

        internal static readonly BGId IndexOrder = new BGId("5SfKk3oBuEe4UGNXnhqJuQ");

        //order matters
        private static readonly List<Sorter> Sorters = new List<Sorter>()
        {
            new Sorter(typeof(BGFieldRelationSingleContract), (field, desc, data) =>
            {
                var relation = (BGFieldRelationSingleContract)field;

                object Selector(BGEntity e) => SingleRelationFilter(relation, e);

                return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
            }),
            new Sorter(typeof(BGFieldRelationMultipleContract), (field, desc, data) =>
            {
                var relation = (BGFieldRelationMultipleContract)field;

                object Selector(BGEntity e) => MultiRelationFilter(relation, e);

                return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
            }),
            //view field should precede many relational fields  
            new Sorter(typeof(BGFieldViewRelationSingleContract), (field, desc, data) =>
            {
                var relation = (BGFieldViewRelationSingleContract)field;

                object Selector(BGEntity e) => SingleRelationFilter(relation, e);

                return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
            }),
            new Sorter(typeof(BGFieldViewRelationMultiple), (field, desc, data) =>
            {
                var relation = (BGFieldViewRelationMultiple)field;

                object Selector(BGEntity e) => MultiRelationFilter(relation, e);

                return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
            }),
            new Sorter(typeof(BGFieldManyRelationsSingleContract), (field, desc, data) =>
            {
                var relation = (BGFieldManyRelationsSingleContract)field;

                object Selector(BGEntity e) => SingleRelationFilter(relation, e);

                return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
            }),
            new Sorter(typeof(BGFieldManyRelationsMultiple), (field, desc, data) =>
            {
                var relation = (BGFieldManyRelationsMultiple)field;

                object Selector(BGEntity e) => MultiRelationFilter(relation, e);

                return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
            }),
            new Sorter(typeof(BGFieldBoolNullable), (field, desc, data) => SortNullable((BGFieldBoolNullable)field, desc, data)),
            new Sorter(typeof(BGFieldIntNullable), (field, desc, data) => SortNullable((BGFieldIntNullable)field, desc, data)),
            new Sorter(typeof(BGFieldLongNullable), (field, desc, data) => SortNullable((BGFieldLongNullable)field, desc, data)),
            new Sorter(typeof(BGFieldFloatNullable), (field, desc, data) => SortNullable((BGFieldFloatNullable)field, desc, data)),
            new Sorter(typeof(BGFieldDoubleNullable), (field, desc, data) => SortNullable((BGFieldDoubleNullable)field, desc, data))
        };

        private static object SingleRelationFilter(BGFieldContract<BGEntity> relation, BGEntity entity) => relation[entity.Index]?.Name;

        private static object MultiRelationFilter(BGFieldContract<List<BGEntity>> relation, BGEntity entity)
        {
            var related = relation[entity.Index];
            return related == null || related.Count == 0 ? null : related[0].Name;
        }


        private static List<BGEntity> SortNullable<T>(BGFieldCachedStructNullableA<T> fieldNullable, bool isSortDescending, List<BGEntity> data) where T : struct
        {
            T? KeySelector(BGEntity entity) => fieldNullable[entity.Index];

            return isSortDescending ? data.OrderByDescending(KeySelector).ToList() : data.OrderBy(KeySelector).ToList();
        }

        private readonly BGMetaEntity meta;

        private BGId sortFieldId;
        private bool isSortDescending;

        private BGId previousSortField;

        public BGId SortFieldId => sortFieldId;

        public BGEntityTableSorter(BGMetaEntity meta)
        {
            this.meta = meta;
            var sortField = BGSettingsEditor.Model.GetSortField(meta.Id);
            isSortDescending = BGSettingsEditor.Model.GetSortOrder(meta.Id);
            if (sortField.IsEmpty || !meta.HasField(sortField)) sortFieldId = IndexOrder;
            else sortFieldId = sortField;
            AttachListeners();
        }

        public List<BGEntity> Sort(List<BGEntity> data)
        {
            if (sortFieldId == IndexOrder)
            {
                if (isSortDescending) data.Reverse();
            }
            else
            {
                var sortField = meta.GetField(sortFieldId, false);
                if (sortField != null)
                {
                    if (typeof(IComparable).IsAssignableFrom(sortField.ValueType))
                    {
                        object KeySelector(BGEntity entity)
                        {
                            return sortField.GetValue(entity.Id);
                        }

                        data = isSortDescending ? data.OrderByDescending(KeySelector).ToList() : data.OrderBy(KeySelector).ToList();
                    }
                    else if (TryGetSorter(sortField, out var sorter)) data = sorter(sortField, isSortDescending, data);
                    else sortFieldId = IndexOrder;
                }
                else sortFieldId = IndexOrder;
            }

            return data;
        }

        private static bool TryGetSorter(BGField field, out Func<BGField, bool, List<BGEntity>, List<BGEntity>> result)
        {
            result = null;
            foreach (var sorter in Sorters)
            {
                if (!sorter.Type.IsAssignableFrom(field.GetType())) continue;
                result = sorter.Func;
                return true;
            }
            return false;
        }

        public bool OnHeaderClick(BGTableView<BGEntity>.Column column)
        {
            if (column == null) return false;
            var newId = BGId.Empty;
            if (column.IsServiceColumn)
            {
                if (string.Equals(column.Name, BGTableEntities.IndexColumnName)) newId = IndexOrder;
                else BGEditorUtility.Exit("This column does not support sorting");
            }
            else if (column is BGIdColumnI) BGEditorUtility.Exit("Id column does not support sorting");
            else if (!(column is BGFieldColumnI fieldColumn)) BGEditorUtility.Exit("This column does not support sorting");
            else
            {
                var field = fieldColumn.Field;
                if (field != null)
                {
                    BGEditorUtility.ExitIf(!typeof(IComparable).IsAssignableFrom(field.ValueType) && !TryGetSorter(field, out var _), "This column does not support sorting");
                    newId = field.Id;
                }
            }

            if (newId.IsEmpty) return false;

            previousSortField = sortFieldId;
            if (sortFieldId == newId) isSortDescending = !isSortDescending;
            else sortFieldId = newId;
            BGSettingsEditor.Model.SetSortField(meta.Id, sortFieldId, isSortDescending);

            AttachListeners();
            SortChanged?.Invoke();
            return true;
        }

        public GUIStyle GetTableHeaderStyle(BGTableView<BGEntity>.Column column)
        {
            var sortColumn = false;
            if (column.IsServiceColumn) sortColumn = SortFieldId == IndexOrder && string.Equals(column.Name, BGTableEntities.IndexColumnName);
            else if(column is BGFieldColumnI fieldColumn)
            {
                var field = fieldColumn.Field;
                sortColumn = field != null && field.Id == SortFieldId;
            }

            if (!sortColumn) return null;

            return isSortDescending ? BGStyle.CellHeaderDesc : BGStyle.CellHeaderAsc;
        }

        private void AttachListeners()
        {
            if (!previousSortField.IsEmpty && meta.HasField(previousSortField)) meta.GetField(previousSortField).ValueChanged -= SortFieldChanged;

            var sortField = meta.GetField(sortFieldId, false);
            if (sortField != null) sortField.ValueChanged += SortFieldChanged;
        }

        private void SortFieldChanged(object sender, BGEventArgsField e) => SortFieldValueChanged?.Invoke();

        public void Dispose()
        {
            if (meta.HasField(sortFieldId)) meta.GetField(sortFieldId).ValueChanged -= SortFieldChanged;
        }

        private class Sorter
        {
            public Type Type { get; }
            public Func<BGField, bool, List<BGEntity>, List<BGEntity>> Func { get; }

            public Sorter(Type type, Func<BGField, bool, List<BGEntity>, List<BGEntity>> func)
            {
                Type = type;
                Func = func;
            }
        }
    }
}