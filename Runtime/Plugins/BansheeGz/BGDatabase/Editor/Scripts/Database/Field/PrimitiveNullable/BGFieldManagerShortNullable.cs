/*
<copyright file="BGFieldManagerShortNullable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerShortNullable : BGFieldManagerNullableA<short>
    {
        protected override short Edit(short value, BGFieldViewContext fieldContext) => BGFieldManagerShort.Show(value, fieldContext);
    }
}