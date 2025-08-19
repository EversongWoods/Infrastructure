/*
<copyright file="BGAddonManagerSettings.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGAddonManagerSettings : BGAddonManagerA
    {
        public override BGView GetView()
        {
            return new BGPaneSettings();
        }
    }
}