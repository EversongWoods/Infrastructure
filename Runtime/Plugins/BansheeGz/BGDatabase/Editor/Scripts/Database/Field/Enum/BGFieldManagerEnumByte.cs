/*
<copyright file="BGFieldManagerEnumByte.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerEnumByte : BGFieldManagerEnumAbstract<byte>
    {
        protected override void NewField(BGMetaEntity meta, string name, Type enumType)
        {
            new BGFieldEnumByte(meta, name, enumType);
        }
    }
}