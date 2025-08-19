/*
<copyright file="BGAddonManagerMT.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGAddonManagerMT : BGAddonManagerA
    {
        public override BGView GetView()
        {
            return new BGPaneMT();
        }
    }
}