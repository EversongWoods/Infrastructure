/*
<copyright file="BGHiddenFieldsFilter.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGHiddenFieldsFilter
    {
        private readonly BGMetaEntity meta;
        private ColumnsTable table;
        public Action OnChange { get; set; }

        public bool On => !BGUtil.IsEmpty(BGSettingsEditor.Model.GetHiddenFieldsList(meta.Id));

        public BGHiddenFieldsFilter(BGMetaEntity meta)
        {
            this.meta = meta;
            RemoveObsolete(meta, BGSettingsEditor.Model.GetHiddenFieldsList(meta.Id), false);
        }

        public void Gui()
        {
            BGEditorUtility.HelpBox("Mark the fields you want to be hidden", MessageType.Info);
            BGEditorUtility.Assign(ref table, () => new ColumnsTable(this)
            {
                HeightProvider = () => BGTableEntitiesSetting.PopupHeight
            });
            table.Gui();
        }
        
        internal static void RemoveObsolete(BGMetaEntity meta, List<string> list,  bool useServiceIds)
        {
            if (BGUtil.IsEmpty(list)) return;
            var relationIds = new HashSet<string>(BGReverseRelationColumn.GetReverseRelations(meta).ConvertAll(BGReverseRelationColumn.GetColumnId));
            for (var i = list.Count - 1; i >= 0; i--)
            {
                var id = list[i];
                if(useServiceIds && BGEntityColumnOrder.IsServiceColumn(id)) continue;
                if (BGId.TryParse(id, out var bgId) && meta.HasField(bgId)) continue;
                if (relationIds.Contains(id)) continue;
                list.RemoveAt(i);
            }
        }

        private class ColumnsTable : BGEntityColumnsTable
        {
            private readonly BGHiddenFieldsFilter filter;
            public ColumnsTable(BGHiddenFieldsFilter filter) : base(null, filter.meta, false)
            {
                this.filter = filter;
                UseScrollView = true;

                Add(new ColumnString("Name", column => column.Name)
                {
                    GetWidth = () => 200
                });
                Add(new ColumnBool("Hidden", field =>
                {
                    var list = BGSettingsEditor.Model.GetHiddenFieldsList(filter.meta.Id);
                    return !BGUtil.IsEmpty(list) && list.Contains(field.ColumnId);
                }, (column, val) =>
                {
                    if (val) BGSettingsEditor.Model.AddHiddenField(filter.meta.Id, column.ColumnId);
                    else BGSettingsEditor.Model.RemoveHiddenField(filter.meta.Id, column.ColumnId);

                    filter.OnChange?.Invoke();
                })
                {
                    GetWidth = () => 60
                });
            }

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                {
                    if (BGEditorUtility.Button("Select all", 80))
                    {
                        foreach (var column in Provider()) BGSettingsEditor.Model.AddHiddenField(filter.meta.Id, column.ColumnId);
                        filter.OnChange?.Invoke();
                    }

                    if (BGEditorUtility.Button("Unselect all", 82))
                    {
                        foreach (var column in Provider()) BGSettingsEditor.Model.RemoveHiddenField(filter.meta.Id, column.ColumnId);
                        filter.OnChange?.Invoke();
                    }

                    GUILayout.FlexibleSpace();
                });
            }
        }
    }
}