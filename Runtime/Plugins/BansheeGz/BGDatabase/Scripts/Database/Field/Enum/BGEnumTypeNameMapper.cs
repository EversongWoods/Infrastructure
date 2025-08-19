/*
<copyright file="BGFieldEnumTypeNameMapper.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public interface BGEnumTypeNameMapper
    {
        string Map(string oldName);
    }
}