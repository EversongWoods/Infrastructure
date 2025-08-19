/*
<copyright file="BGFieldManagerIntNullable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerIntNullable : BGFieldManagerNullableA<int>
    {
        protected override int Edit(int value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerInt.Show(value, fieldContext);
        }
    }
}