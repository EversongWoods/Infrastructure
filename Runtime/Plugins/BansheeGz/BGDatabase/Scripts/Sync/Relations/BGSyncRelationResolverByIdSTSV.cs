/*
<copyright file="BGSyncRelationResolverByIdSTSV.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public class BGSyncRelationResolverByIdSTSV : BGSyncRelationResolverByIdST
    {
        public BGSyncRelationResolverByIdSTSV(BGField relation, BGRepo backUpRepo) : base( relation, backUpRepo)
        {
        }

        protected override string ToExternalFormatInternal(string value)
        {
            if (value.Length != 22 || !BGId.TryParse(value, out var toEntityId)) return value;

            var backupEntity = backUpMeta[toEntityId];
            return BGFieldRelationSingle.IdToString(toEntityId, backupEntity);
        }
    }
}