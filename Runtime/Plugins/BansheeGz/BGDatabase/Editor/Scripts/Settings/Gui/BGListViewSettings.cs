/*
<copyright file="BGListViewSettings.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public partial class BGListViewSettings : BGListViewWithView
    {
        public BGListViewSettings(List<ListItemWithView> list) : base("Settings", list)
        {
        }
    }
}