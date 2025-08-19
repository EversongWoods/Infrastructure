/*
<copyright file="BGFieldManagerEnumShort.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerEnumShort : BGFieldManagerEnumAbstract<short>
    {
        protected override void NewField(BGMetaEntity meta, string name, Type enumType)
        {
            new BGFieldEnumShort(meta, name, enumType);
        }
    }
}