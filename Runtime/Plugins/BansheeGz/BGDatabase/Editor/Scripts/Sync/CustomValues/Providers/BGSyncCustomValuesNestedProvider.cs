/*
<copyright file="BGSyncCustomValuesNestedProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    internal class BGSyncCustomValuesNestedProvider : BGSyncCustomFieldValuesManager.IFieldValueProvider
    {
        private readonly BGFieldRelationSingleContract relation;
        private readonly BGField<string>[] fields;
        private readonly BGSyncRelationResolverByIdNested nestedDelegate;
        public BGSyncCustomValuesNestedProvider(BGFieldRelationSingleContract relation, List<BGMetaEntity> metas)
        {
            this.relation = relation;
            fields = BGSyncCustomValuesMSProvider.InitNameFields(relation.Meta.Repo.CountMeta, metas);
            nestedDelegate = new BGSyncRelationResolverByIdNested(relation, relation.Repo)
            {
                NameProvider = NameProvider
            };
        }

        private string NameProvider(BGEntity entity)
        {
            var nameField = fields[entity.Meta.Index];
            string name;
            if (nameField != null)
            {
                name = nameField[entity.Index];
                if (string.IsNullOrEmpty(name)) name = entity.Name;
            }
            else name= entity.Name;
            return string.IsNullOrEmpty(name) ? "noname" : name;
        }

        public string ToString(BGField field, int entityIndex) => nestedDelegate.ToExternalFormat(entityIndex);
    }
}