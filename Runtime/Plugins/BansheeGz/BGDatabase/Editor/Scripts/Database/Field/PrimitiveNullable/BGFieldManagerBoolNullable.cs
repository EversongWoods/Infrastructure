/*
<copyright file="BGFieldManagerBoolNullable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerBoolNullable : BGFieldManagerNullableA<bool>
    {
        protected override bool Edit(bool value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerBool.Show(value, fieldContext);
        }
    }
}