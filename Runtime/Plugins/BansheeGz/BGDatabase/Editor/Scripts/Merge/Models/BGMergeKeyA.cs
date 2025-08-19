/*
<copyright file="BGMergeKeyA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeKeyA : BGMergeModelA
    {
        private readonly BGKey key;

        public BGKey Key => key;

        public override SourceEnum Source => SourceEnum.Key;

        public override string SourceName => key.FullName;

        public override string SourceId => key.Id.ToString();

        public override int Order => 22;

        protected BGMergeKeyA(BGRepo repo, BGRepo repo2, BGKey key) : base(repo, repo2) => this.key = key;
    }
}