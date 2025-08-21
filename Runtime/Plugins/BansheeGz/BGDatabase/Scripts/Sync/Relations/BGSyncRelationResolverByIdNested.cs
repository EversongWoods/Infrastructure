/*
<copyright file="BGSyncRelationResolverByIdNested.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Text;

namespace Origine.BGDatabase
{
    public class BGSyncRelationResolverByIdNested : BGSyncRelationResolver
    {
        private readonly StringBuilder builder = new StringBuilder();
        private readonly BGFieldRelationSingleContract relation;
        private readonly BGMetaEntity backUpMeta;
        public Func<BGEntity, string> NameProvider;

        public BGSyncRelationResolverByIdNested(BGFieldRelationSingleContract relation, BGRepo backUpRepo)
        {
            this.relation = relation;
            if (backUpRepo != null) backUpMeta = backUpRepo.GetMeta(relation.ToId);
        }
        public void ToDatabase(int index, string value) => BGUtil.FromString(relation, index, value);

        public string ToExternalFormat(int index)
        {
            if (backUpMeta == null) return BGUtil.ToString(relation, index);
            var toEntityId = relation.GetStoredValue(index);
            if (toEntityId.IsEmpty) return null;
            var backupEntity = backUpMeta[toEntityId];

            //nested
            builder.Length = 0;
            //fill all names
            FillNamesRecursively(backUpMeta, backupEntity);
            //append ID
            Append(toEntityId.ToString());
            return builder.ToString();
        }

        //should we replace recursion with a loop?
        private void FillNamesRecursively(BGMetaEntity meta, BGEntity entity)
        {
            if (meta is BGMetaNestedContract nested) FillNamesRecursively(nested.Owner, entity != null ? nested.OwnerRelation[entity.Index] : null);

            if (entity == null) Append("none");
            else
            {
                var name = NameProvider == null ? entity.Name : NameProvider(entity);
                Append(string.IsNullOrEmpty(name) ? "noname" : name);
            }
        }

        private void Append(string value)
        {
            if (builder.Length > 0) builder.Append(BGFieldRelationSingle.ValueIdSeparator);
            builder.Append(value);
        }
    }
}