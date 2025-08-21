/*
<copyright file="BGFieldLocalizedI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public partial interface BGFieldLocalizedI : BGFieldLocalizationI, BGRelationI, BGFieldWithCustomConfigI, BGFieldRelationSingleI
    {
        BGEntity GetTo(int entityIndex);
        void SetStoredValue(int entityIndex, BGId relatedId);
        BGId GetStoredValue(int entityIndex);
    }
}