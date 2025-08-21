/*
<copyright file="BGSyncCustomValuesValueProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    internal class BGSyncCustomValuesValueProvider : BGSyncCustomFieldValuesManager.IFieldValueProvider
    {
        public string ToString(BGField field, int entityIndex) => field.GetValue(entityIndex)?.ToString();
    }
}