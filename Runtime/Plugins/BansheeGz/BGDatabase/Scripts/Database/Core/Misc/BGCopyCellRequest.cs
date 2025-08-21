/*
<copyright file="BGCopyCellValueRequest.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    public class BGCopyCellRequest
    {
        public BGField FromField;
        public int FromEntityIndex;
        public int ToEntityIndex;
        public bool FireEvent;

        public BGCopyCellRequest()
        {
        }

        public BGCopyCellRequest(BGField fromField, int fromEntityIndex, int toEntityIndex)
        {
            FromField = fromField;
            FromEntityIndex = fromEntityIndex;
            ToEntityIndex = toEntityIndex;
        }

        public void Copy<T>(BGField<T> toField, Action setAction)
        {
            if (FromEntityIndex < 0 || ToEntityIndex < 0 || FromField.IsDeleted) return;

            if (FireEvent)
            {
                if (toField.AreStoredValuesEqual(FromField, ToEntityIndex, FromEntityIndex)) return;

                if (!(FromField is BGField<T> fromField))
                    throw new Exception($"Incompatible field type for copy cell operation, type1={toField.GetType().FullName}, " +
                                        $"type2={FromField.GetType().FullName}");

                var valueFrom = fromField[FromEntityIndex];
                var valueTo = toField[ToEntityIndex];
                var entityTo = toField.Meta[ToEntityIndex];
                toField.FireBeforeValueChanged(entityTo, valueTo, valueFrom);
                setAction();
                toField.FireValueChanged(entityTo, valueTo, valueFrom);
            }
            else setAction();
        }
        public void CopyStored<T, TStoreType>(BGFieldContract<T, TStoreType> toField, Action setAction)
        {
            if (FromEntityIndex < 0 || ToEntityIndex < 0 || FromField.IsDeleted) return;

            if (FireEvent)
            {
                if (toField.AreStoredValuesEqual(FromField, ToEntityIndex, FromEntityIndex)) return;

                if (!(FromField is BGFieldContract<T, TStoreType> fromField))
                    throw new Exception($"Incompatible field type for copy cell operation, type1={toField.GetType().FullName}, " +
                                        $"type2={FromField.GetType().FullName}");

                var valueFrom = fromField.GetStoredValue(FromEntityIndex);
                var valueTo = toField.GetStoredValue(ToEntityIndex);
                var entityTo = toField.Meta[ToEntityIndex];
                setAction();
                toField.FireStoredValueChanged(entityTo, valueTo, valueFrom);
            }
            else setAction();
        }
        

    }
}