/*
<copyright file="BGFieldManagerGuidNullable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerGuidNullable : BGFieldManagerNullableA<Guid>
    {
        protected override Guid Edit(Guid value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerGuid.Show(value, fieldContext);
        }
    }
}