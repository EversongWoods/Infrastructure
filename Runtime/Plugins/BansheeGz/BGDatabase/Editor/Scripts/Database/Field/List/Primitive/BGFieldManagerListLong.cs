/*
<copyright file="BGFieldManagerListLong.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListLong : BGFieldManagerListA<long>
    {
        protected override long Show(long value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerLong.Show(value, fieldContext);
        }
    }
}