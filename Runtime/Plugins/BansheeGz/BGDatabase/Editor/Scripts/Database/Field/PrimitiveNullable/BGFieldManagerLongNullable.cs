/*
<copyright file="BGFieldManagerLongNullable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerLongNullable : BGFieldManagerNullableA<long>
    {
        protected override long Edit(long value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerLong.Show(value, fieldContext);
        }
    }
}