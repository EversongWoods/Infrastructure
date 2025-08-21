/*
<copyright file="BGMergeEntityOrderChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeEntityOrderChanged : BGMergeOrderChangedA<BGEntity>
    {
        private readonly BGMetaEntity meta;
        private readonly BGMetaEntity meta2;

        public override SourceEnum Source => SourceEnum.Entities;


        public override string SourceName => BGMergeMetaA.TwoMetaSourceName(meta, meta2);


        public BGMergeEntityOrderChanged(BGMetaEntity meta, BGMetaEntity meta2) : base(meta.Repo, meta2.Repo)
        {
            this.meta = meta;
            this.meta2 = meta2;
        }

        protected override void SwapObjects(int index, int index2)
        {
            meta.SwapEntities(index, index2);
        }

        protected override BGEntity Get(BGId id)
        {
            return meta.GetEntity(id);
        }

        protected override BGEntity Get2(int i)
        {
            return meta2.GetEntity(i);
        }

        protected override int Count2 => meta2.CountEntities;
    }
}