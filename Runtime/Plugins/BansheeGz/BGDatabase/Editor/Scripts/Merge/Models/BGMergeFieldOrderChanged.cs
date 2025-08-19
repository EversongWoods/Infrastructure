/*
<copyright file="BGMergeFieldOrderChanged.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeFieldOrderChanged : BGMergeOrderChangedA<BGField>
    {
        private readonly BGMetaEntity meta;
        private readonly BGMetaEntity meta2;

        public override SourceEnum Source => SourceEnum.Fields;

        public override string SourceName => BGMergeMetaA.TwoMetaSourceName(meta, meta2);

        public BGMergeFieldOrderChanged(BGMetaEntity meta, BGMetaEntity meta2) : base(meta.Repo, meta2.Repo)
        {
            this.meta = meta;
            this.meta2 = meta2;
        }

        protected override void SwapObjects(int index, int index2)
        {
            meta.SwapFields(index, index2);
        }

        protected override BGField Get(BGId id)
        {
            return meta.GetField(id, false);
        }

        protected override BGField Get2(int index)
        {
            return meta2.GetField(index);
        }

        protected override int Count2 => meta2.CountFields;
    }
}