/*
<copyright file="BGCloneContextMeta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    public class BGCloneContextMeta
    {
        public readonly BGRepo repo;
        public readonly Predicate<BGId> metaFilter;
        public readonly Predicate<BGField> fieldFilter;
        public readonly bool copyValues;
        public readonly Predicate<BGEntity> entityFilter;

        public Action<BGField> OnAfterFieldCreated;

        public BGMetaEntity TargetMeta;
        public byte[] CustomConfig;

        public BGCloneContextMeta(BGRepo repo, Predicate<BGId> metaFilter, Predicate<BGField> fieldFilter, bool copyValues, Predicate<BGEntity> entityFilter)
        {
            this.repo = repo;
            this.metaFilter = metaFilter;
            this.fieldFilter = fieldFilter;
            this.copyValues = copyValues;
            this.entityFilter = entityFilter;
        }
    }
}