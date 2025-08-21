/*
<copyright file="BGMergeConflictEntityOrder.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictEntityOrder : BGMergeConflictA
    {
        private readonly BGMetaEntity meta1;
        private readonly BGMetaEntity meta2;

        public BGMergeConflictEntityOrder(BGMetaEntity meta1, BGMetaEntity meta2) : base(BGMergeModelA.SourceEnum.Entities)
        {
            this.meta1 = meta1;
            this.meta2 = meta2;
        }

        public override string Value0 => "";
        public override string Value1 => "";
        public override string Value2 => "";
        public override string Object => "Order";

        public override string Details => "entities order changed";

        public override void ApplyInternal()
        {
            new BGMergeEntityOrderChanged(meta1, meta2).Apply();
        }
    }
}