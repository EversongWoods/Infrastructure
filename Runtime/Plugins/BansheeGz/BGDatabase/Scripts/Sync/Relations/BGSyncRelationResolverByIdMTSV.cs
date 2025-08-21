/*
<copyright file="BGSyncRelationResolverByIdMTSV.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public class BGSyncRelationResolverByIdMTSV : BGSyncRelationResolverByIdMT
    {

        public BGSyncRelationResolverByIdMTSV(BGFieldManyRelationsSingleContract relation, BGRepo backUpRepo): base((BGField)relation, backUpRepo)
        {
        }

        protected override string ToExternalFormatInternal(string value)
        {
            var rowRef = BGFieldRelationMA<BGEntity, BGRowRef>.StringToRowRef(value);
            if (rowRef.IsEmpty) return value;
            //since it's an export- using backUpRepo works fine
            return BGFieldRelationMA<BGEntity, BGRowRef>.RowRefToString(rowRef, backUpRepo);
        }
    }
    
}