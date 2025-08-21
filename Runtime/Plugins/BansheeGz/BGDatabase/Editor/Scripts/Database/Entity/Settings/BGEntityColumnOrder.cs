/*
<copyright file="BGEntityColumnOrder.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityColumnOrder
    {
        //default order of service columns
        private static readonly Dictionary<string, int> ServiceId2Position = new Dictionary<string, int>
        {
            { BGEntitiesServiceColumn.IdId.ToString(), -8 },
            { BGEntitiesServiceColumn.SelectedId.ToString(), -7 },
            { BGEntitiesServiceColumn.DeleteId.ToString(), 8 },
            { BGEntitiesServiceColumn.DataProtectionEditId.ToString(), 9 },
            { BGEntitiesServiceColumn.ValidId.ToString(), -4 },
            { BGEntitiesServiceColumn.PopupEditorId.ToString(), -3 },
            { BGEntitiesServiceColumn.IndexId.ToString(), -2 },
        };

        private readonly BGMetaEntity meta;
        private ColumnsTable table;

        public bool On => !BGUtil.IsEmpty(BGSettingsEditor.Model.GetFieldsOrderList(meta.Id));

        public Action OnChange { get; set; }

        internal static bool IsServiceColumn(string id) => ServiceId2Position.ContainsKey(id);
        

        public BGEntityColumnOrder(BGMetaEntity meta)
        {
            this.meta = meta;
            BGHiddenFieldsFilter.RemoveObsolete(meta, BGSettingsEditor.Model.GetFieldsOrderList(meta.Id), true);
        }

        //========================== Public
        public void Gui()
        {
            BGEditorUtility.HelpBox("Choose the column and move it up or down", MessageType.Info);
            BGEditorUtility.Assign(ref table, () => new ColumnsTable(this)
            {
                HeightProvider = () => BGTableEntitiesSetting.PopupHeight
            });
            table.Gui();
        }
        public void Sort(List<BGTableEntitiesColumn> columns)
        {
            var id2Pos = GetColumnPositions(BGSettingsEditor.Model.GetFieldsOrderList(meta.Id) ?? new List<string>());
            var id2ColumnPos = GetColumnsIndexes(meta);
            columns.Sort((o1, o2) => CompareById(id2Pos, id2ColumnPos, o1.ColumnId, o2.ColumnId));
            
        }

        //========================== Private
        private static Dictionary<string, int> GetColumnPositions(List<string> list)
        {
            var id2Pos = new Dictionary<string, int>();
            for (var i = 0; i < list.Count; i++) id2Pos[list[i]] = i;
            return id2Pos;
        }

        private static Dictionary<string, int> GetColumnsIndexes(BGMetaEntity meta)
        {
            var id2ColumnPos = new Dictionary<string, int>();
            var index = 0;
            meta.ForEachField(field => id2ColumnPos.Add(field.Id.ToString(), index++));
            foreach (var relation in BGReverseRelationColumn.GetReverseRelations(meta)) id2ColumnPos.Add(BGReverseRelationColumn.GetColumnId(relation), index++);
            return id2ColumnPos;
        }

        private static int CompareById(Dictionary<string, int> id2Pos, Dictionary<string, int> id2FieldPos, string o1Id, string o2Id)
        {
            if (o1Id == o2Id) return 0;

            //try to find in setting list
            if (!id2Pos.TryGetValue(o1Id, out var pos1)) pos1 = -1;
            if (!id2Pos.TryGetValue(o2Id, out var pos2)) pos2 = -1;

            var hasPos1 = pos1 != -1;
            var hasPos2 = pos2 != -1;
            switch (hasPos1)
            {
                case true when hasPos2:
                    return pos1.CompareTo(pos2);
                case true:
                    return -1;
            }

            if (hasPos2) return 1;

            //try to find in service columns
            if (!ServiceId2Position.TryGetValue(o1Id, out var servicePos1)) servicePos1 = -1;
            if (!ServiceId2Position.TryGetValue(o2Id, out var servicePos2)) servicePos2 = -1;
            var hasServicePos1 = servicePos1 != -1;
            var hasServicePos2 = servicePos2 != -1;
            switch (hasServicePos1)
            {
                case true when hasServicePos2:
                    return servicePos1.CompareTo(servicePos2);
                case true:
                    return Math.Sign(servicePos1);
            }

            if (hasServicePos2) return -Math.Sign(servicePos2);


            //get physical index
            return BGUtil.Get(id2FieldPos, o1Id).CompareTo(BGUtil.Get(id2FieldPos, o2Id));
        }

        private class ColumnsTable : BGEntityColumnsTable
        {
            private readonly BGEntityColumnOrder columnOrder;
            private readonly HashSet<BGEntityColumnReference> selected = new HashSet<BGEntityColumnReference>();

            public ColumnsTable(BGEntityColumnOrder columnOrder) : base(null, columnOrder.meta, true)
            {
                this.columnOrder = columnOrder;
                UseScrollView = true;

                Add(new ColumnString("Name", column => column.Name)
                {
                    GetWidth = () => 240
                });

                Add(new ColumnBool("Selected", column => selected.Contains(column), (column, val) =>
                {
                    if (!selected.Add(column)) selected.Remove(column);
                })
                {
                    GetWidth = () => 60
                });
            }

            protected override void Provide(List<BGEntityColumnReference> columns)
            {
                var list = BGSettingsEditor.Model.GetFieldsOrderList(columnOrder.meta.Id);
                if (list == null || list.Count == 0) return;

                //need to sort
                var id2Pos = GetColumnPositions(list);
                var id2ColumnPos = GetColumnsIndexes(columnOrder.meta);
                columns.Sort((o1, o2) => CompareById(id2Pos, id2ColumnPos, o1.ColumnId, o2.ColumnId));
            }

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                {
                    using (BGUsingEditor.DisableGUI(selected.Count==0))
                    {
                        if (BGEditorUtility.Button("Move up", 80)) Move(true);

                        if (BGEditorUtility.Button("Move down", 82)) Move(false);
                    }

                    GUILayout.FlexibleSpace();
                    if (BGEditorUtility.Button("Reset to default", 110))
                    {
                        BGSettingsEditor.Model.SetFieldsOrderList(columnOrder.meta.Id, new List<string>());
                        columnOrder.OnChange?.Invoke();
                    }

                });
            }

            private void Move(bool up)
            {
                if (selected.Count == 0) return;
                var list = new List<BGEntityColumnReference>(Provider());
                var indexes = new List<int>(selected.Count);
                var min = int.MaxValue;
                var max = -1;
                foreach (var column in selected)
                {
                    var index = list.IndexOf(column);
                    if (index == -1) continue;

                    if (min > index) min = index;
                    if (max < index) max = index;
                    indexes.Add(index);
                }

                if (indexes.Count == 0) return;

                if (up && min == 0) return;
                if (!up && max == list.Count - 1) return;

                BGEditorUtility.ResetHotControl();

                indexes.Sort();
                if (!up) indexes.Reverse();

                foreach (var index in indexes) Swap(list, index, up ? index - 1 : index + 1);
                BGSettingsEditor.Model.SetFieldsOrderList(columnOrder.meta.Id, list.ConvertAll(column => column.ColumnId));
                columnOrder.OnChange?.Invoke();
            }

            private void Swap(List<BGEntityColumnReference> list, int index1, int index2)
            {
                (list[index1], list[index2]) = (list[index2], list[index1]);
            }
        }
    }
}