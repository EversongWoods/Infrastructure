/*
<copyright file="BGMergeAddonChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Text;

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
        public override string Details
        {
            get
            {
                var stringBuilder = new StringBuilder();
                AddDetail(stringBuilder, "Config", Addon.ConfigToString(), addon2.ConfigToString());
                return stringBuilder.ToString();
            }
        }

        public override void Apply()
        {
            Addon.ConfigFromString(addon2.ConfigToString());
        }
    }
}