/*
<copyright file="BGMergeAddonChanged.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeAddonChanged : BGMergeAddonA
    {
        private readonly BGAddon addon2;

        public override OperationEnum Operation => OperationEnum.Changed;

        public BGMergeAddonChanged(BGRepo repo, BGRepo repo2, BGAddon addon, BGAddon addon2) : base(repo, repo2, addon)
        {
            this.addon2 = addon2;
        }

        public override void Apply()
        {
            Addon.ConfigFromString(addon2.ConfigToString());
        }
    }
}