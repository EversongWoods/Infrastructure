/*
<copyright file="BGEntityColumnOrder.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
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
        private static readonly BGId IdId = new BGId("0j5h6+Lwn0ewQ8jLDSdB5g");
        private static readonly BGId DeleteId = new BGId("9lphVHAqxUWBt2frnu7DwQ");
        private static readonly BGId ValidId = new BGId("gF/JHCtLxkSlRuwSLY5shQ");
        private static readonly BGId IndexId = new BGId("euWR8mIRgkGT8YGvjtG+eA");
        private static readonly BGId SelectedId = new BGId("ytYyC/RwDEK4LJkx9IFlZw");
        private static readonly BGId DataProtectionEditId = new BGId("Fj2aEAE+q0e/KEb6nPZiwA");

        //default order of service columns
        private static readonly Dictionary<BGId, int> ServiceId2Position = new Dictionary<BGId, int>
        {
            { IdId, -8 },
            { SelectedId, -7 },
            { DeleteId, 8 },
            { DataProtectionEditId, 9 },
            { ValidId, -4 },
            { IndexId, -2 }
        };

        private readonly BGMetaEntity meta;
        private FieldsTable table;

        public Action OnChange { get; set; }

        public BGEntityColumnOrder(BGMetaEntity meta)
        {
            this.meta = meta;
        }

        public void Gui()
        {
            BGEditorUtility.HelpBox("Choose the column and move it up or down", MessageType.Info);
            BGEditorUtility.Assign(ref table, () => new FieldsTable(this));
            table.Gui();
        }


        private static Dictionary<BGId, int> GetFieldPositions(List<string> list)
        {
            var id2Pos = new Dictionary<BGId, int>();
            for (var i = 0; i < list.Count; i++) id2Pos[BGId.Parse(list[i])] = i;
            return id2Pos;
        }

        private static Dictionary<BGId, int> GetFieldsIndexes(BGMetaEntity meta)
        {
            var id2FieldPos = new Dictionary<BGId, int>();
            var index = 0;
            meta.ForEachField(field => id2FieldPos.Add(field.Id, index++));
            return id2FieldPos;
        }

        public void Sort(List<BGTableView<BGEntity>.Column> columns)
        {
            var id2Pos = GetFieldPositions(BGSettingsEditor.Model.GetFieldsOrderList(meta.Id) ?? new List<string>());
            var id2FieldPos = GetFieldsIndexes(meta);
            columns.Sort((o1, o2) => CompareById(id2Pos, id2FieldPos, GetColumnId(o1), GetColumnId(o2)));
        }

        private BGId GetColumnId(BGTableView<BGEntity>.Column column)
        {
            if (column.IsServiceColumn)
                //service columns
                switch (@column.Name)
                {
                    case BGTableEntities.IndexColumnName:
                    {
                        return IndexId;
                    }
                    case BGTableEntities.ValidColumnName:
                    {
                        return ValidId;
                    }
                    case BGTableEntities.DeleteColumnName:
                    {
                        return DeleteId;
                    }
                    case BGTableEntities.SelectedColumnName:
                    {
                        return SelectedId;
                    }
                    case BGTableEntities.ProtectEditColumnName:
                    {
                        return DataProtectionEditId;
                    }
                    default:
                    {
                        throw new BGException("Unknown service column: $", @column.Name);
                    }
                }

            //id column
            if (string.Equals(column.Name, BGTableEntities.IdColumnName) && column is BGIdColumnI) return IdId;

            //field column
            return meta.GetFieldId(column.Name);
        }

        private static int CompareById(Dictionary<BGId, int> id2Pos, Dictionary<BGId, int> id2FieldPos, BGId o1Id, BGId o2Id)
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

        private class FieldsTable : BGTableView<BGObjectWithNameI>
        {
            private readonly BGEntityColumnOrder columnOrder;
            private readonly List<BGObjectWithNameI> fieldsList = new List<BGObjectWithNameI>();

            private BGObjectWithNameI selected;

            public FieldsTable(BGEntityColumnOrder columnOrder) : base(null, null)
            {
                this.columnOrder = columnOrder;
                UseScrollView = true;
                Provider = () =>
                {
                    var meta = columnOrder.meta;
                    fieldsList.Clear();
                    fieldsList.Add(new WannaBeField(IdId, "_id"));
                    fieldsList.Add(new WannaBeField(ValidId, "_isValid (may be hidden)"));
                    fieldsList.Add(new WannaBeField(IndexId, "_index"));
                    fieldsList.Add(new WannaBeField(SelectedId, "_selected"));
                    meta.ForEachField(field => fieldsList.Add(field));
                    fieldsList.Add(new WannaBeField(DeleteId, "_deleteButton"));

                    var list = BGSettingsEditor.Model.GetFieldsOrderList(meta.Id);
                    if (list == null || list.Count <= 0) return fieldsList;


                    //need to sort
                    var id2Pos = GetFieldPositions(list);
                    var id2FieldPos = GetFieldsIndexes(meta);
                    fieldsList.Sort((o1, o2) => CompareById(id2Pos, id2FieldPos, o1.Id, o2.Id));

                    return fieldsList;
                };

                Add(new ColumnString("Name", field => field.Name)
                {
                    GetWidth = () => 240
                });

                Add(new ColumnBool("Selected", field => Equals(selected, field), (field, val) => selected = Equals(selected, field) ? null : field)
                {
                    GetWidth = () => 60
                });
/*
                Add(new ColumnWithButton("U", () => BGStyle.Up, field => "", field =>
                {
                    MoveColumn(field, true);
                })
                {
                    GetWidth = () => BGUtil.MinRowHeight
                });
                Add(new ColumnWithButton("D", () => BGStyle.Down, field => "", field =>
                {
                    MoveColumn(field, false);
                })
                {
                    GetWidth = () => BGUtil.MinRowHeight
                });
*/
            }

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                {
                    if (BGEditorUtility.Button("Move up", 80))
                    {
                        BGEditorUtility.ExitIf(selected == null, "Please, choose a column first");
                        MoveColumn(selected, true);
                    }

                    if (BGEditorUtility.Button("Move down", 80))
                    {
                        BGEditorUtility.ExitIf(selected == null, "Please, choose a column first");
                        MoveColumn(selected, false);
                    }

                    if (BGEditorUtility.Button("Reset to default", 110))
                    {
                        BGSettingsEditor.Model.SetFieldsOrderList(columnOrder.meta.Id, new List<string>());
                        columnOrder.OnChange?.Invoke();
                    }

                    GUILayout.FlexibleSpace();
                });
            }

            private void MoveColumn(BGObjectWithNameI field, bool up)
            {
                var list = Provider();
                var index = list.IndexOf(field);
                var movingUp = up && index > 0;
                var movingDown = !up && index < list.Count - 1 && index >= 0;
                switch (movingUp)
                {
                    //cant move
                    case false when !movingDown:
                        return;
                    case true:
                        Swap(list, index, index - 1);
                        break;
                    default:
                        Swap(list, index, index + 1);
                        break;
                }


                var newList = new List<string>();
                foreach (var f in list)
                {
                    var id = f.Id.ToString();
                    if (!newList.Contains(id)) newList.Add(id);
                }

                BGSettingsEditor.Model.SetFieldsOrderList(columnOrder.meta.Id, newList);

                columnOrder.OnChange?.Invoke();
                GUIUtility.ExitGUI();
            }

            private void Swap(List<BGObjectWithNameI> list, int index1, int index2)
            {
                (list[index1], list[index2]) = (list[index2], list[index1]);
            }
        }

        private class WannaBeField : BGObjectWithNameI
        {
            private readonly BGId id;
            private readonly string name;

            public WannaBeField(BGId id, string name)
            {
                this.id = id;
                this.name = name;
            }

            public BGId Id => id;

            public string Name => name;

            protected bool Equals(WannaBeField other)
            {
                return id.Equals(other.id);
            }

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj)) return false;
                if (ReferenceEquals(this, obj)) return true;
                if (obj.GetType() != GetType()) return false;
                return Equals((WannaBeField)obj);
            }

            public override int GetHashCode()
            {
                return id.GetHashCode();
            }

            public static bool operator ==(WannaBeField left, WannaBeField right)
            {
                return Equals(left, right);
            }

            public static bool operator !=(WannaBeField left, WannaBeField right)
            {
                return !Equals(left, right);
            }
        }
    }
}