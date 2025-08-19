/*
<copyright file="BGMergeAddonA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeAddonA : BGMergeModelA
    {
        private readonly BGAddon addon;

        public BGAddon Addon => addon;

        public override SourceEnum Source => SourceEnum.Addon;


        public override string SourceName => addon.Name;

        public override int Order => 1;

        protected BGMergeAddonA(BGRepo repo, BGRepo repo2, BGAddon addon) : base(repo, repo2)
        {
            this.addon = addon;
        }
    }
}