/*
<copyright file="BGMergeFieldChanged.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeFieldChanged : BGMergeFieldA
    {
        private readonly BGField field2;

        public override OperationEnum Operation => OperationEnum.Changed;

        public BGMergeFieldChanged(BGField field, BGField field2) : base(field.Meta.Repo, field2.Meta.Repo, field)
        {
            this.field2 = field2;
        }

        public override void Apply()
        {
            if (!string.Equals(Field.Name, field2.Name)) Field.Name = field2.Name;
            if (!string.Equals(Field.DefaultValue, field2.DefaultValue)) Field.DefaultValue = field2.DefaultValue;
            if (!string.Equals(Field.Comment, field2.Comment)) Field.Comment = field2.Comment;
            if (!string.Equals(Field.ConfigToString(), field2.ConfigToString())) Field.ConfigFromString(field2.ConfigToString());
        }
    }
}