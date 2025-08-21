/*
<copyright file="BGDiagramMoreFields.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramMoreFields : Button
    {
        private const int PopupHeight = 400;
        private readonly List<BGField> fields;

        public BGDiagramMoreFields(BGMetaEntity meta, List<BGField> fields) : base()
        {
            this.fields = fields;
            text = $"{fields.Count - BGDiagramMetaNode.MaxFields} more...";

            name = meta.Id.ToString() + "more";
            style.marginTop = 4;
            style.marginLeft = 4;
            style.marginBottom = 4;
            style.marginRight = 4;
            style.unityTextAlign = TextAnchor.MiddleRight;

            clicked += OnClick;
        }

        private void OnClick()
        {
            var table = new FieldsTable(fields);
            BGPopup.Popup("Fields", 300, PopupHeight, popup =>
            {
                table.Gui();
            });
        }

        private class FieldsTable : BGTableView<BGField>
        {
            private readonly List<BGField> fields;
            private readonly List<BGField> result = new List<BGField>();
            private bool showAll;

            public FieldsTable(List<BGField> fields) : base("Fields", null)
            {
                Provider = () =>
                {
                    if (showAll) return fields;
                    result.Clear();
                    result.AddRange(fields.GetRange(BGDiagramMetaNode.MaxFields, fields.Count - BGDiagramMetaNode.MaxFields));
                    return result;
                };
                Add(new ColumnString("name", field => field.Name)
                {
                    GetWidth = () => 150
                });
                Add(new ColumnString("type", BGDiagramField.GetFieldType)
                {
                    GetWidth = () => 130
                });
                HeightProvider = () => PopupHeight;
            }

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
                {
                    BGEditorUtility.Toggle("Show all" + (showAll ? "" : $" ({BGDiagramMetaNode.MaxFields} is hidden)"), showAll, b => showAll = b);
                });
            }
        }
    }
}