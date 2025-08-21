/*
<copyright file="BGMergeIndexA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeIndexA : BGMergeModelA
    {
        public BGIndex Index { get; protected set; }

        public override SourceEnum Source => SourceEnum.Index;

        public override string SourceName => Index.FullName;

        public override string SourceId => Index.Id.ToString();

        public override int Order => 23;

        protected BGMergeIndexA(BGRepo repo, BGRepo repo2, BGIndex index) : base(repo, repo2) => this.Index = index;
    }
}