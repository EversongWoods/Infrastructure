/*
<copyright file="BGSyncCustomValuesSMProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Text;

namespace Origine.BGDatabase.Editor
{
    internal class BGSyncCustomValuesSMProvider : BGSyncCustomFieldValuesManager.IFieldValueProvider
    {
        private readonly BGFieldRelationMultipleContract relation;
        private readonly BGField<string> nameField;
        private readonly StringBuilder builder = new StringBuilder();
        public BGSyncCustomValuesSMProvider(BGFieldRelationMultipleContract relation, BGField<string> nameField)
        {
            this.relation = relation;
            this.nameField = nameField;
        }

        public string ToString(BGField field, int entityIndex)
        {
            var related = relation[entityIndex];
            if (related == null || related.Count == 0) return null;
            builder.Length = 0;
            foreach (var entity in related)
            {
                if (builder.Length != 0) builder.Append('|');
                AppendName(builder, nameField[entity.Index], entity);
                builder.Append(entity.Id);
            }
            return builder.ToString();
        }
        internal static void AppendName(StringBuilder builder, string name, BGEntity entity)
        {
            if (string.IsNullOrEmpty(name)) name = entity.Name;
            if (!string.IsNullOrEmpty(name)) name = BGFieldRelationMultiple.TrimEntityName(name);
            builder.Append(!string.IsNullOrEmpty(name) ? name : "noname");
            builder.Append('_');
        }
    }
}