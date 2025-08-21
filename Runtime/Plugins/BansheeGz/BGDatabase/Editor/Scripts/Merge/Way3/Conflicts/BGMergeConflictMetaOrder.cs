/*
<copyright file="BGMergeConflictMetaOrder.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictMetaOrder : BGMergeConflictA
    {
        private readonly BGRepo repo1;
        private readonly BGRepo repo2;
        public BGMergeConflictMetaOrder(BGRepo repo1, BGRepo repo2) : base(BGMergeModelA.SourceEnum.Metas)
        {
            this.repo1 = repo1;
            this.repo2 = repo2;
        }

        public override string Value0 => "";
        public override string Value1 => "";
        public override string Value2 => "";
        public override string Object => "Order";

        public override string Details => "metas order changed";

        public override void ApplyInternal()
        {
            new BGMergeMetaOrderChanged(repo1, repo2).Apply();
        }
    }
}