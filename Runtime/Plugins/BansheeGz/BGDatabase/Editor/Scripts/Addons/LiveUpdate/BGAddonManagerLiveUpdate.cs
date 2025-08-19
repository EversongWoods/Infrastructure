/*
<copyright file="BGAddonManagerLiveUpdate.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGAddonManagerLiveUpdate : BGAddonManagerA
    {
        public override BGView GetView()
        {
            return new BGPaneLiveUpdate();
        }
    }
}