/*
<copyright file="BGPinnedColumnFilter.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPinnedColumnFilter
    {
        public const int MaxPinnedColumns = 8;
        public Action OnChange { get; set; }
        private FieldsTable table;
        private IncludedFieldsTable includedTable;
        private readonly BGMetaEntity meta;

        public bool On => !BGUtil.IsEmpty(BGSettingsEditor.Model.GetPinnedColumns(meta.Id));

        public BGPinnedColumnFilter(BGMetaEntity meta)
        {
            this.meta = meta;
            BGHiddenFieldsFilter.RemoveObsolete(meta, BGSettingsEditor.Model.GetPinnedColumns(meta.Id),true);
        }

        public void Gui()
        {
            BGEditorUtility.HelpBox("Mark pinned column", MessageType.Info);
            BGEditorUtility.Assign(ref table, () => new FieldsTable(this)
            {
                HeightProvider = () => BGTableEntitiesSetting.PopupHeight
            });
            BGEditorUtility.Assign(ref includedTable, () => new IncludedFieldsTable(this));
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Vertical(() => includedTable.Gui());
                BGEditorUtility.Vertical(() => table.Gui());
                GUILayout.FlexibleSpace();
            });
        }


        private class IncludedFieldsTable : BGTableView<BGEntityColumnReference>
        {
            private readonly BGPinnedColumnFilter pinnedColumns;
            private readonly BGMetaEntity meta;
            private readonly List<BGEntityColumnReference> fieldsList = new List<BGEntityColumnReference>();

            public IncludedFieldsTable(BGPinnedColumnFilter pinnedColumns) : base($"Pinned (max={MaxPinnedColumns})", null)
            {
                this.pinnedColumns = pinnedColumns;
                meta = pinnedColumns.meta;

                Provider = () =>
                {
                    var list = BGSettingsEditor.Model.GetPinnedColumns(meta.Id);
                    var reverseRelations = BGReverseRelationColumn.GetReverseRelations(meta);

                    fieldsList.Clear();
                    if (list != null)
                    {
                        foreach (var idStr in list)
                        {
                            if (idStr == BGEntitiesServiceColumn.IdId.ToString()) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.IdId, "_id"));
                            else if (idStr == BGEntitiesServiceColumn.ValidId.ToString()) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.ValidId, "_isValid"));
                            else if (idStr == BGEntitiesServiceColumn.IndexId.ToString()) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.IndexId, "_index"));
                            else if (idStr == BGEntitiesServiceColumn.SelectedId.ToString()) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.SelectedId, "_selected"));
                            else if (idStr == BGEntitiesServiceColumn.PopupEditorId.ToString()) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.PopupEditorId, "_popupEditor"));
                            else if (idStr == BGEntitiesServiceColumn.DeleteId.ToString()) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.DeleteId, "_deleteButton"));
                            else
                            {
                                if (BGId.TryParse(idStr, out var id))
                                {
                                    var field = meta.GetField(id, false);
                                    if (field != null) fieldsList.Add(new BGEntityColumnReference(field));
                                }
                                else
                                {
                                    var relation = reverseRelations.Find(f => BGReverseRelationColumn.GetColumnId(f) == idStr);
                                    if(relation!=null) fieldsList.Add(new BGEntityColumnReference(BGReverseRelationColumn.GetColumnId(relation), relation.FullName));
                                }
                            }
                        }
                    }

                    return fieldsList;
                };
                Add(new ColumnString("Name", field => field.Name)
                {
                    GetWidth = () => 160
                });

                Add(new ColumnWithButton("U", () => BGStyle.ButtonMoveUp, i => "", i =>
                {
                    var list = BGSettingsEditor.Model.GetPinnedColumns(meta.Id);
                    var idStr = i.ColumnId.ToString();
                    var index = list.FindIndex(s => s == idStr);
                    if (index > 0)
                    {
                        Swap(list, index, index - 1);
                        BGSettingsEditor.Model.SetPinnedColumns(meta.Id, list);
                        pinnedColumns.OnChange?.Invoke();
                        GUIUtility.ExitGUI();
                    }
                })
                {
                    IsDisabled = i =>
                    {
                        var list = BGSettingsEditor.Model.GetPinnedColumns(meta.Id);
                        if (list == null || list.Count == 0) return true;
                        return list[0] == i.ColumnId.ToString();
                    },
                    GetWidth = () => BGEditorUtility.MinRowHeight
                });
                Add(new ColumnWithButton("D", () => BGStyle.ButtonMoveDown, i => "", i =>
                {
                    var list = BGSettingsEditor.Model.GetPinnedColumns(meta.Id);
                    var idStr = i.ColumnId.ToString();
                    var index = list.FindIndex(s => s == idStr);
                    if (index != -1 && index < list.Count - 1)
                    {
                        Swap(list, index, index + 1);
                        BGSettingsEditor.Model.SetPinnedColumns(meta.Id, list);
                        pinnedColumns.OnChange?.Invoke();
                        GUIUtility.ExitGUI();
                    }
                })
                {
                    IsDisabled = i =>
                    {
                        var list = BGSettingsEditor.Model.GetPinnedColumns(meta.Id);
                        if (list == null || list.Count == 0) return true;
                        return list[list.Count - 1] == i.ColumnId.ToString();
                    },
                    GetWidth = () => BGEditorUtility.MinRowHeight
                });
                Add(new ColumnWithButton("R", () => BGStyle.ButtonDelete, i => "", i =>
                {
                    var list = BGSettingsEditor.Model.GetPinnedColumns(meta.Id);
                    var idStr = i.ColumnId.ToString();
                    list.RemoveAll(s => s == idStr);
                    BGSettingsEditor.Model.SetPinnedColumns(meta.Id, list);
                    pinnedColumns.OnChange?.Invoke();
                    GUIUtility.ExitGUI();
                })
                {
                    GetWidth = () => BGEditorUtility.MinRowHeight
                });
            }

            private void Swap<T>(List<T> list, int index1, int index2)
            {
                (list[index1], list[index2]) = (list[index2], list[index1]);
            }
        }

        private class FieldsTable : BGTableView<BGEntityColumnReference>
        {
            private readonly BGPinnedColumnFilter pinnedColumns;
            private readonly List<BGEntityColumnReference> fieldsList = new List<BGEntityColumnReference>();
            private readonly BGMetaEntity meta;

            private BGObjectWithNameI selected;

            public FieldsTable(BGPinnedColumnFilter pinnedColumns) : base("Not pinned", null)
            {
                this.pinnedColumns = pinnedColumns;
                meta = pinnedColumns.meta;

                UseScrollView = true;
                Provider = () =>
                {
                    fieldsList.Clear();
                    var list = BGSettingsEditor.Model.GetPinnedColumns(meta.Id);

                    if (!IsPinned(list, BGEntitiesServiceColumn.IdId)) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.IdId, "_id"));
                    if (!IsPinned(list, BGEntitiesServiceColumn.ValidId)) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.ValidId, "_isValid (may be hidden)"));
                    if (!IsPinned(list, BGEntitiesServiceColumn.IndexId)) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.IndexId, "_index"));
                    if (!IsPinned(list, BGEntitiesServiceColumn.SelectedId)) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.SelectedId, "_selected"));
                    if (!IsPinned(list, BGEntitiesServiceColumn.PopupEditorId)) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.PopupEditorId, "_popupEditor (may be hidden)"));
                    meta.ForEachField(field => fieldsList.Add(new BGEntityColumnReference(field)), field => !IsPinned(list, field.Id));
                    foreach (var relation in BGReverseRelationColumn.GetReverseRelations(meta, field => !IsPinned(list,  BGReverseRelationColumn.GetColumnId(field)))) 
                        fieldsList.Add(new BGEntityColumnReference(BGReverseRelationColumn.GetColumnId(relation), relation.FullName));
                    if (!IsPinned(list, BGEntitiesServiceColumn.DeleteId)) fieldsList.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.DeleteId, "_deleteButton"));

                    return fieldsList;
                };

                Add(new ColumnString("Name", field => field.Name)
                {
                    GetWidth = () => 160
                });
                Add(new ColumnWithButton("A", () => BGStyle.ButtonAdd, i => "", i =>
                {
                    var list = BGSettingsEditor.Model.GetPinnedColumns(meta.Id) ?? new List<string>();
                    list.Add(i.ColumnId.ToString());
                    BGSettingsEditor.Model.SetPinnedColumns(meta.Id, list);
                    pinnedColumns.OnChange?.Invoke();
                    GUIUtility.ExitGUI();
                })
                {
                    IsDisabled = i =>
                    {
                        var list = BGSettingsEditor.Model.GetPinnedColumns(meta.Id);
                        return list?.Count >= MaxPinnedColumns;
                    },
                    GetWidth = () => BGEditorUtility.MinRowHeight
                });
            }

            protected bool IsPinned(List<string> list, BGId id) => IsPinned(list, id.ToString());
            protected bool IsPinned(List<string> list, string id) => list?.Contains(id) ?? false;
        }
    }
}