/*
<copyright file="BGMergeConflictAddonChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictAddonChanged : BGMergeConflictA
    {
        private readonly BGAddon addon0;
        private readonly BGAddon addon1;
        private readonly BGAddon addon2;

        public override string Value1 => addon1.ConfigToString();
        public override string Value2 => addon2.ConfigToString();
        public override string Value0 => addon0?.ConfigToString() ?? "N/A";

        public override string Object => "Config";

        public BGMergeConflictAddonChanged(BGAddon addon0, BGAddon addon1, BGAddon addon2) : base(BGMergeModelA.SourceEnum.Addon)
        {
            this.addon0 = addon0;
            this.addon1 = addon1;
            this.addon2 = addon2;
        }

        public override void ApplyInternal()
        {
            addon1.ConfigFromString(addon2.ConfigToString());
        }
    }
}