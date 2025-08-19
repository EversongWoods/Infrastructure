/*
<copyright file="BGFieldLocalizedI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public partial interface BGFieldLocalizedI : BGFieldLocalizationI, BGRelationI, BGFieldWithCustomConfigI
    {
        BGId ToId { get; }
        BGEntity GetTo(int entityIndex);
    }
}