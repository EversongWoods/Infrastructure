/*
<copyright file="BGMergeFieldA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeFieldA : BGMergeModelA
    {
        private readonly BGField field;

        public BGField Field => field;

        public override SourceEnum Source => SourceEnum.Field;

        public override string SourceName => field.FullName;

        public override string SourceId => Field.Id.ToString();

        public override int Order => 20;

        protected BGMergeFieldA(BGRepo repo, BGRepo repo2, BGField field) : base(repo, repo2)
        {
            this.field = field;
        }
    }
}