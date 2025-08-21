/*
<copyright file="BGSyncRelationResolverFieldMTSV.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public class BGSyncRelationResolverFieldMTSV : BGSyncRelationResolverFieldMT
    {
        private BGFieldManyRelationsSingleContract relationField => (BGFieldManyRelationsSingleContract)relation;
        public BGSyncRelationResolverFieldMTSV(List<BGSyncRowResolver> rowResolvers, BGFieldManyRelationsSingleContract relation, BGRepo backupRepo) 
            : base(rowResolvers, (BGField)relation, backupRepo)
        {
        }

        protected override void ToDatabaseInternal(int index, string value)
        {
            var rowRef = Resolve(value);
            // if (rowRef == null) throw new BGException("Can not resolve referenced entity for $ field, using $ as a reference.", relation.FullName, value);
            relation.FromString(index, BGFieldRelationMA<BGEntity, BGRowRef>.RowRefToString(rowRef));
        }

        public override string ToExternalFormat(int index)
        {
            var value = relationField.GetStoredValue(index);
            if (value.IsEmpty) return null;
            return Resolve(value);
        }
    }
}