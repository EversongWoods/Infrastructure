/*
<copyright file="BGTableViewFilterSortFields.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGTableViewFilterSortFields : BGTableView<BGFilterFunctionRoot.SortField>
    {
        public BGTableViewFilterSortFields(BGFilterFunctionRoot root) : base("Sort Fields", null)
        {
            Provider = () => root.SortFields;
            var meta = root.Meta;
            Add(new ColumnString("Name", field => meta.GetField(field.FieldId).Name)
            {
                GetWidth = () => 200
            });
            Add(new ColumnBool("Desc", field => field.Descending, (field, b) =>
            {
                field.Descending = b;
            })
            {
                GetWidth = () => 60
            });

            Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, field => "", field =>
            {
                root.SortFields.Remove(field);
            })
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight
            });
        }
    }
}