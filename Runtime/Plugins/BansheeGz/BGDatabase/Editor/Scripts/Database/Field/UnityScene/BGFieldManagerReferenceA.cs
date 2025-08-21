/*
<copyright file="BGFieldManagerReferenceA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGFieldManagerReferenceA<T> : BGFieldManagerA
    {
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var typedField = (BGFieldReferenceA<T>)field;

            var storedValue = typedField.GetStoredValue(entity.Index);
            var newValue = BGFieldManagerId.Show(storedValue, fieldContext);
            if (storedValue == newValue) return;
            typedField.SetStoredValue(entity.Index, newValue);
        }
    }
}