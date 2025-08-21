/*
<copyright file="BGSyncCustomValuesEmptyProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGSyncCustomValuesEmptyProvider : BGSyncCustomFieldValuesManager.IFieldValueParser
    {
        public void ToDatabase(BGEntity entity, string formattedValue, string value)
        {
        }
    }
}