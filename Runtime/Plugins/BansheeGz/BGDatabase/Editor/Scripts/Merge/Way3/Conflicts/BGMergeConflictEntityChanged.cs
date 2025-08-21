/*
<copyright file="BGMergeConflictEntityChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictEntityChanged : BGMergeConflictA
    {
        private readonly BGField field0;
        private readonly BGField field1;
        private readonly BGField field2;
        private readonly BGEntity entity0;
        private readonly BGEntity entity1;
        private readonly BGEntity entity2;

        public BGField Field1 => field1;

        public BGField Field2 => field2;

        public BGEntity Entity1 => entity1;

        public BGEntity Entity2 => entity2;

        public BGField Field0 => field0;
        public BGEntity Entity0 => entity0;

        public BGMergeConflictEntityChanged(BGField field0, BGField field1, BGField field2, BGEntity entity0, BGEntity entity1, BGEntity entity2) : base(BGMergeModelA.SourceEnum.Entity)
        {
            this.field0 = field0;
            this.field1 = field1;
            this.field2 = field2;
            this.entity0 = entity0;
            this.entity1 = entity1;
            this.entity2 = entity2;
        }

        public override string Value0 => field0 == null || entity0 == null ? "N/A" : field0.ToString(entity0.Index);
        public override string Value1 => field1.ToString(entity1.Index);

        public override string Value2 => field2.ToString(entity2.Index);
        public override string Object => "Field[" + field1.Name + "]";

        public override void ApplyInternal()
        {
            field1.CopyValue(field2, entity2.Id, entity2.Index, entity1.Id);
        }
    }
}