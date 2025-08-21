/*
<copyright file="BGMergePartitionConflict.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergePartitionConflict : BGMergeConflictA
    {
        private readonly BGMergeAddonA Delegate;
            
        public override string Value1 => "";
        public override string Value2 => "";
        public override string Value0 => "N/A";

        public override string Object => Delegate.Details;

        public BGMergePartitionConflict(BGMergeAddonA Delegate) : base(BGMergeModelA.SourceEnum.Addon)
        {
            this.Delegate = Delegate;
        }

        public override void ApplyInternal() => Delegate.Apply();
    }
}