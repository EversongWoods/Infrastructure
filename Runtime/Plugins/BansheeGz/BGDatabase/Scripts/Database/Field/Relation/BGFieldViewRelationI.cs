/*
<copyright file="BGFieldViewRelationI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public interface BGFieldViewRelationI
    {
        BGId ViewId { get; }
        BGMetaView View { get; }
    }
}