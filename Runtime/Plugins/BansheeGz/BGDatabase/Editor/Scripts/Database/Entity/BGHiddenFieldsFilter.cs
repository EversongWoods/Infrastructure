/*
<copyright file="BGHiddenFieldsFilter.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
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
        private FieldsTable table;
        public Action OnChange { get; set; }

        public BGHiddenFieldsFilter(BGMetaEntity meta)
        {
            this.meta = meta;
            var hiddenFieldsIds = BGSettingsEditor.Model.GetHiddenFieldsList(meta.Id);
            if (!BGUtil.IsEmpty(hiddenFieldsIds))
                for (var i = hiddenFieldsIds.Count - 1; i >= 0; i--)
                    if (!meta.HasField(hiddenFieldsIds[i]))
                        hiddenFieldsIds.RemoveAt(i);
        }

        public void Gui()
        {
            BGEditorUtility.HelpBox("Mark the fields you want to be hidden", MessageType.Info);
            BGEditorUtility.Assign(ref table, () => new FieldsTable(this));
            table.Gui();
        }

        private class FieldsTable : BGTableView<BGField>
        {
            private readonly BGHiddenFieldsFilter filter;
            private readonly List<BGField> fieldsList = new List<BGField>();

            public FieldsTable(BGHiddenFieldsFilter filter) : base(null, null)
            {
                this.filter = filter;
                UseScrollView = true;
                Provider = () => filter.meta.FindFields(fieldsList);

                Add(new ColumnString("Name", field => field.Name)
                {
                    GetWidth = () => 200
                });
                Add(new ColumnBool("Hidden", field =>
                {
                    var list = BGSettingsEditor.Model.GetHiddenFieldsList(filter.meta.Id);
                    return !BGUtil.IsEmpty(list) && list.Contains(field.Id);
                }, (field, val) =>
                {
                    if (val) BGSettingsEditor.Model.AddHiddenField(filter.meta.Id, field.Id);
                    else BGSettingsEditor.Model.RemoveHiddenField(filter.meta.Id, field.Id);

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
                        filter.meta.ForEachField(field => BGSettingsEditor.Model.AddHiddenField(filter.meta.Id, field.Id));
                        filter.OnChange?.Invoke();
                    }

                    if (BGEditorUtility.Button("Unselect all", 80))
                    {
                        filter.meta.ForEachField(field => BGSettingsEditor.Model.RemoveHiddenField(filter.meta.Id, field.Id));
                        filter.OnChange?.Invoke();
                    }

                    GUILayout.FlexibleSpace();
                });
            }
        }
    }
}