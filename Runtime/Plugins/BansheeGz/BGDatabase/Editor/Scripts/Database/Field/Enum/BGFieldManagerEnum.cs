/*
<copyright file="BGFieldManagerEnum.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerEnum : BGFieldManagerEnumAbstract<int>
    {
        protected override void NewField(BGMetaEntity meta, string name, Type enumType)
        {
            new BGFieldEnum(meta, name, enumType);
        }
    }
}