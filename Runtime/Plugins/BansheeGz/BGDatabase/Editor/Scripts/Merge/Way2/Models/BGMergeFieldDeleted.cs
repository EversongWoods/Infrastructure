/*
<copyright file="BGMergeFieldDeleted.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeFieldDeleted : BGMergeFieldA
    {
        public override OperationEnum Operation => OperationEnum.Deleted;

        public BGMergeFieldDeleted(BGRepo repo2, BGField field) : base(field.Meta.Repo, repo2, field)
        {
        }

        public override void Apply()
        {
            BGMergeMetaA.Check(Field, "field");
            CheckNotSystem(Field);
            Field.Delete();
        }
    }
}