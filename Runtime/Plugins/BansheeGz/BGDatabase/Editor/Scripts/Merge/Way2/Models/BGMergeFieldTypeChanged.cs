/*
<copyright file="BGMergeFieldTypeChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeFieldTypeChanged : BGMergeFieldA
    {
        private readonly BGField field2;

        public override OperationEnum Operation => OperationEnum.Changed;

        //before all field operations?
        public override int Order => 19;

        public override string Details
        {
            get
            {
                var fieldType = BGAttribute.GetName(Field.GetType());
                var fieldType2 = BGAttribute.GetName(field2.GetType());
                return $"Type changed ({fieldType}->{fieldType2})";
            }
        }
        
        public BGMergeFieldTypeChanged(BGField field, BGField field2) : base(field.Meta.Repo, field2.Meta.Repo, field) => this.field2 = field2;

        public override void Apply()
        {
            BGChangeFieldTypeWindow.ChangeFieldType(Field, m => field2.Clone(m, Field.Id));
        }
    }
}