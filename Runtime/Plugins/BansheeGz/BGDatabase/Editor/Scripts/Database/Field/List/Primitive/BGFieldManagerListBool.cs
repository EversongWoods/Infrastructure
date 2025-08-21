/*
<copyright file="BGFieldManagerListBool.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListBool : BGFieldManagerListA<bool>
    {
        protected override bool Show(bool value, BGFieldViewContext fieldContext) => BGFieldManagerBool.Show(value, fieldContext);
    }
}