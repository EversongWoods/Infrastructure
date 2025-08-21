/*
<copyright file="BGSyncCustomValuesMMProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Text;

namespace Origine.BGDatabase.Editor
{
    internal class BGSyncCustomValuesMMProvider : BGSyncCustomFieldValuesManager.IFieldValueProvider
    {
        private readonly BGFieldManyRelationsMultiple relation;
        private readonly BGField<string>[] fields;
        private readonly StringBuilder builder = new StringBuilder();
        public BGSyncCustomValuesMMProvider(BGFieldManyRelationsMultiple relation)
        {
            this.relation = relation;
            this.relation = relation;
            fields = BGSyncCustomValuesMSProvider.InitNameFields(relation.Meta.Repo.CountMeta, relation.RelatedMetas);
        }

        public string ToString(BGField field, int entityIndex)
        {
            var related = relation[entityIndex];
            if (related == null || related.Count == 0) return null;
            builder.Length = 0;
            foreach (var entity in related)
            {
                if (builder.Length != 0) builder.Append('|');
                    
                builder.Append(entity.MetaName).Append('.');
                var nameField = fields[entity.Meta.Index] ?? entity.Meta.NameField;
                BGSyncCustomValuesSMProvider.AppendName(builder, nameField[entity.Index], entity);
                builder.Append('_').Append(entity.MetaId).Append('_').Append(entity.Id);
            }
            return builder.ToString();
        }
    }
}