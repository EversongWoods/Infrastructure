/*
<copyright file="BGKeyFieldsTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public class BGKeyFieldsTable : BGTableView<BGField>
    {
        private readonly List<BGField> fields = new List<BGField>();
        private float nameWidth = 200;
        public List<BGField> Fields => fields;

        public BGKeyFieldsTable(BGMetaEntity meta, int height) : base("Key fields", null)
        {
            Provider = () => fields;
            UseScrollView = true;
            HeightProvider = () => height;
            Add(new ColumnString("Field", field => field.Name)
            {
                GetWidth = () => nameWidth,
                SetWidth = v => nameWidth = v
            });
            Add(new ColumnWithButton("\u2191", () => BGStyle.ButtonMoveUp, field => "", field =>
            {
                var index = fields.IndexOf(field);
                Swap(index, index - 1);
            })
            {
                GetWidth = () => BGEditorUtility.MinRowHeight,
                IsDisabled = field => fields.IndexOf(field) == 0
            });
            Add(new ColumnWithButton("\u2193", () => BGStyle.ButtonMoveDown, field => "", field =>
            {
                var index = fields.IndexOf(field);
                Swap(index, index + 1);
            })
            {
                GetWidth = () => BGEditorUtility.MinRowHeight,
                IsDisabled = field => fields.IndexOf(field) == fields.Count - 1
            });
            Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, field => "", field =>
            {
                fields.Remove(field);
                BGEditorUtility.ExitGui();
            })
            {
                GetWidth = () => BGEditorUtility.MinRowHeight,
            });

            OnAdd = () =>
            {
                var availableFields = meta.FindFields(null, field => field.CanBeUsedAsKey);
                availableFields = availableFields.Except(fields).ToList();
                var fieldsList = new FieldsList(availableFields);
                BGPopup.Popup("Select a field", 400, 400, popup =>
                {
                    if (fieldsList.OnSelect == null)
                    {
                        fieldsList.OnSelect = field =>
                        {
                            fields.Add(field);
                            popup.Close();
                        };
                    }

                    fieldsList.Gui();
                });
            };
        }

        private void Swap(int index1, int index2)
        {
            if (index1 < 0 || index1 >= fields.Count || index2 < 0 || index2 >= fields.Count) return;
            var f1 = fields[index1];
            var f2 = fields[index2];
            fields[index2] = f1;
            fields[index1] = f2;
        }

        private class FieldsList : BGListView<BGField>
        {
            public FieldsList(List<BGField> availableFields) : base("Fields", () => availableFields)
            {
            }
        }
    }
}