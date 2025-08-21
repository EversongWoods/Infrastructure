/*
<copyright file="BGAddonManagerSaveLoad.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGAddonManagerSaveLoad : BGAddonManagerA
    {
        public override BGView GetView()
        {
            return new BGPaneSaveLoad();
        }
    }
}