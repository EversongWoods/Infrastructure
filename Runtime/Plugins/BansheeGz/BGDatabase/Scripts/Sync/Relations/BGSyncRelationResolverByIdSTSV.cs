/*
<copyright file="BGSyncRelationResolverByIdSTSV.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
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
            if (value.Length != 22) return value;

            var toEntityId = new BGId(value);
            return BGFieldRelationSingle.IdToString(toEntityId, backUpMeta[toEntityId]);
        }
    }
}