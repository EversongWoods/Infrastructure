/*
<copyright file="BGSyncCustomValuesSSProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Text;

namespace Origine.BGDatabase.Editor
{
    internal class BGSyncCustomValuesSSProvider : BGSyncCustomFieldValuesManager.IFieldValueProvider
    {
        private readonly BGFieldRelationSingleContract relation;
        private readonly BGField<string> nameField;
        private readonly StringBuilder builder = new StringBuilder();

        public BGSyncCustomValuesSSProvider(BGFieldRelationSingleContract relation, BGField<string> nameField)
        {
            this.relation = relation;
            this.nameField = nameField;
        }

        public string ToString(BGField field, int entityIndex)
        {
            var related = relation[entityIndex];
            if (related == null) return null;
            builder.Length = 0;
            AppendName(builder, nameField[related.Index], related);
            builder.Append(related.Id);
            return builder.ToString();
        }
        internal static void AppendName(StringBuilder builder, string name, BGEntity entity)
        {
            if (string.IsNullOrEmpty(name)) name = entity.Name;
            builder.Append(!string.IsNullOrEmpty(name) ? name : "noname");
            builder.Append('_');
        }
    }
}