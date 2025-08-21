/*
<copyright file="BGMergeConflictFieldOrder.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictFieldOrder : BGMergeConflictA
    {
        private readonly BGMetaEntity meta1;
        private readonly BGMetaEntity meta2;

        public BGMergeConflictFieldOrder(BGMetaEntity meta1, BGMetaEntity meta2) : base(BGMergeModelA.SourceEnum.Fields)
        {
            this.meta1 = meta1;
            this.meta2 = meta2;
        }

        public override string Value0 => "";
        public override string Value1 => "";
        public override string Value2 => "";
        public override string Object => "Order";

        public override string Details => "fields order changed";

        public override void ApplyInternal()
        {
            new BGMergeFieldOrderChanged(meta1, meta2).Apply();
        }
    }
}