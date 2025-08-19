/*
<copyright file="BGSyncRowResolver.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase
{
    public interface BGSyncRowResolver
    {
        BGRowRef FromString(string value);
        string ToString(BGId rowId);

        BGId MetaId { get; }
        string MetaName { get; }
    }
}