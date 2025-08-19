/*
<copyright file="BGSyncRelationResolver.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase
{
    public interface BGSyncRelationResolver
    {
        void ToDatabase(int index, string value);
        string ToExternalFormat(int index);
    }
}