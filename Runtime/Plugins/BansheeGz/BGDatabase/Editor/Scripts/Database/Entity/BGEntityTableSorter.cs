/*
<copyright file="BGEntityTableSorter.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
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


        private readonly Dictionary<Type, Func<BGField, bool, List<BGEntity>, List<BGEntity>>> fieldType2Sorter = new Dictionary<Type, Func<BGField, bool, List<BGEntity>, List<BGEntity>>>
        {
            {
                typeof(BGFieldRelationSingle), (field, desc, data) =>
                {
                    var relation = (BGFieldRelationSingle)field;

                    object Selector(BGEntity e) => SingleRelationFilter(relation, e);

                    return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
                }
            },
            {
                typeof(BGFieldRelationMultiple), (field, desc, data) =>
                {
                    var relation = (BGFieldRelationMultiple)field;

                    object Selector(BGEntity e) => MultiRelationFilter(relation, e);

                    return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
                }
            },
            {
                typeof(BGFieldManyRelationsSingle), (field, desc, data) =>
                {
                    var relation = (BGFieldManyRelationsSingle)field;

                    object Selector(BGEntity e) => SingleRelationFilter(relation, e);

                    return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
                }
            },
            {
                typeof(BGFieldManyRelationsMultiple), (field, desc, data) =>
                {
                    var relation = (BGFieldManyRelationsMultiple)field;

                    object Selector(BGEntity e) => MultiRelationFilter(relation, e);

                    return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
                }
            },
            {
                typeof(BGFieldViewRelationSingle), (field, desc, data) =>
                {
                    var relation = (BGFieldViewRelationSingle)field;

                    object Selector(BGEntity e) => SingleRelationFilter(relation, e);

                    return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
                }
            },
            {
                typeof(BGFieldViewRelationMultiple), (field, desc, data) =>
                {
                    var relation = (BGFieldViewRelationMultiple)field;

                    object Selector(BGEntity e) => MultiRelationFilter(relation, e);

                    return desc ? data.OrderByDescending(Selector).ToList() : data.OrderBy(Selector).ToList();
                }
            },
            {
                typeof(BGFieldBoolNullable), (field, desc, data) => SortNullable((BGFieldBoolNullable)field, desc, data)
            },
            {
                typeof(BGFieldIntNullable), (field, desc, data) => SortNullable((BGFieldIntNullable)field, desc, data)
            },
            {
                typeof(BGFieldLongNullable), (field, desc, data) => SortNullable((BGFieldLongNullable)field, desc, data)
            },
            {
                typeof(BGFieldFloatNullable), (field, desc, data) => SortNullable((BGFieldFloatNullable)field, desc, data)
            },
            {
                typeof(BGFieldDoubleNullable), (field, desc, data) => SortNullable((BGFieldDoubleNullable)field, desc, data)
            }
        };

        private static object SingleRelationFilter(BGField<BGEntity> relation, BGEntity entity)
        {
            var related = relation[entity.Index];
            return related?.Name;
        }

        private static object MultiRelationFilter(BGField<List<BGEntity>> relation, BGEntity entity)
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
                    else if (fieldType2Sorter.ContainsKey(sortField.GetType())) data = fieldType2Sorter[sortField.GetType()](sortField, isSortDescending, data);
                    else sortFieldId = IndexOrder;
                }
                else sortFieldId = IndexOrder;
            }

            return data;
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
            else
            {
                var field = meta.GetField(column.Name, false);
                if (field != null)
                {
                    BGEditorUtility.ExitIf(!typeof(IComparable).IsAssignableFrom(field.ValueType) && !fieldType2Sorter.ContainsKey(field.GetType()),
                        "This column does not support sorting (value type does not implement IComparable interface)");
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
            bool sortColumn;
            if (column.IsServiceColumn) sortColumn = SortFieldId == IndexOrder && string.Equals(column.Name, BGTableEntities.IndexColumnName);
            else
            {
                var field = meta.GetField(column.Name, false);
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
    }
}