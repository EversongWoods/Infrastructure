/*
<copyright file="BGFieldManagerByteNullable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerByteNullable : BGFieldManagerNullableA<byte>
    {
        protected override byte Edit(byte value, BGFieldViewContext fieldContext) => BGFieldManagerByte.Show(value, fieldContext);
    }
}