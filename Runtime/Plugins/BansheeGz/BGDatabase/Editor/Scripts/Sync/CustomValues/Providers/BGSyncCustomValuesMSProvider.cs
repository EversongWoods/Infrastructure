/*
<copyright file="BGSyncCustomValuesMSProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Text;

namespace Origine.BGDatabase.Editor
{
    internal class BGSyncCustomValuesMSProvider : BGSyncCustomFieldValuesManager.IFieldValueProvider
    {
        private readonly BGFieldManyRelationsSingleContract relation;
        private readonly BGField<string>[] fields;
        private readonly StringBuilder builder = new StringBuilder();

        public BGSyncCustomValuesMSProvider(BGFieldManyRelationsSingleContract relation)
        {
            this.relation = relation;
            fields = InitNameFields(relation.Meta.Repo.CountMeta, relation.RelatedMetas);
        }

        public string ToString(BGField field, int entityIndex)
        {
            var related = relation[entityIndex];
            if (related == null) return null;
            builder.Length = 0;
            builder.Append(related.MetaName).Append('.');
            var nameField = fields[related.Meta.Index] ?? related.Meta.NameField;
            BGSyncCustomValuesSSProvider.AppendName(builder, nameField[related.Index], related);
            builder.Append('_').Append(related.MetaId).Append('_').Append(related.Id);
            return builder.ToString();
        }
        internal static BGField<string>[] InitNameFields(int count, List<BGMetaEntity> metas)
        {
            var fields = new BGField<string>[count];
            foreach (var meta in metas)
            {
                var field = BGSyncCustomValuesRegistry.GetNameField(meta);
                if (field != null) fields[meta.Index] = field;
            }
            return fields;
        }
    }
}