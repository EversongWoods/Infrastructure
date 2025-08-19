/*
<copyright file="BGFieldManagerListGuid.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListGuid : BGFieldManagerListA<Guid>
    {
        protected override Guid Show(Guid value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerGuid.Show(value, fieldContext);
        }
    }
}