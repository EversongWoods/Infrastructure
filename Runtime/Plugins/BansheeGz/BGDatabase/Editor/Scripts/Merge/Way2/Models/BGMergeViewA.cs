/*
<copyright file="BGMergeViewA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeViewA  : BGMergeModelA
    {
        private readonly BGMetaView view;

        public BGMetaView View => view;

        public override SourceEnum Source => SourceEnum.View;

        public override string SourceName => view.Name;

        public override string SourceId => View.Id.ToString();
        public override int Order => 24;

        protected BGMergeViewA(BGRepo repo, BGRepo repo2, BGMetaView view) : base(repo, repo2) => this.view = view;
    }
}