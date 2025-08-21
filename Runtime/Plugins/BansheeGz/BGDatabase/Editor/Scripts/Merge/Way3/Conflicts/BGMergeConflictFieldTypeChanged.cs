/*
<copyright file="BGMergeConflictFieldTypeChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictFieldTypeChanged : BGMergeConflictA
    {
        private readonly BGField field0;
        private readonly BGField field1;
        private readonly BGField field2;

        public override string Object => "Field.Type";

        public override string Value0 => field0 == null ? "N/A" : BGAttribute.GetName(field0.GetType());
        public override string Value1 => BGAttribute.GetName(field1.GetType());
        public override string Value2 => BGAttribute.GetName(field2.GetType());

        public BGMergeConflictFieldTypeChanged(BGField field0, BGField field1, BGField field2) : base(BGMergeModelA.SourceEnum.Field)
        {
            this.field0 = field0;
            this.field1 = field1;
            this.field2 = field2;
            PriorityConflict = true;
        }

        public override void ApplyInternal()
        {
            BGChangeFieldTypeWindow.ChangeFieldType(field1, m => field2.Clone(m, field1.Id));
        }
    }
}