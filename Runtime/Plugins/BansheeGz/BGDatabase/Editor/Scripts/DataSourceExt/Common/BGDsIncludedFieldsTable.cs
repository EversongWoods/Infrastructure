/*
<copyright file="BGDsFieldsTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGDsIncludedFieldsTable: BGTableView<BGField>
    {
        private readonly List<BGField> fields = new List<BGField>();
        public int Count => fields.Count;
        private float nameWidth = 300;
        private float includedWidth = 80;
        public BGDsIncludedFieldsTable(string name, Predicate<BGField> isAffected,  
            Predicate<BGField> isIncluded, Action<BGField, bool> setIncluded, Action<BGDsIncludedFieldsTable> additionalColumns) : base(name, null)
        {
            UseScrollView = true;
            Add(new ColumnString("Field name", field => field.FullName)
            {
                GetWidth = () => nameWidth,
                SetWidth = w => nameWidth = w,
            });
            additionalColumns?.Invoke(this);
            Add(new ColumnBool("Is included", field => isIncluded(field), setIncluded){
                GetWidth = () => includedWidth,
                SetWidth = w => includedWidth = w,
            });
            Provider = () => GetFields(isAffected);
        }

        private List<BGField> GetFields(Predicate<BGField> isAffected)
        {
            fields.Clear();
            BGRepo.I.ForEachField(field => fields.Add(field), isAffected);
            return fields;
        }
    }
}