/*
<copyright file="BGPartitionTools.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGPartitionTools
    {
        private static readonly FieldConverterFactory Factory = new FieldConverterFactory();

        private static readonly HashSet<Type> NullableFields = new HashSet<Type> { typeof(BGFieldByteNullable), typeof(BGFieldShortNullable), typeof(BGFieldIntNullable) };
        private static readonly HashSet<Type> SimpleFields = new HashSet<Type> { typeof(BGFieldByte), typeof(BGFieldShort), typeof(BGFieldInt) };

        public static void SimpleToNullable() => ConvertFields(SimpleFields);

        public static void NullableToSimple()
        {
            if (NullableFieldsHaveError()) return;
            ConvertFields(NullableFields);
        }

        private static bool NullableFieldsHaveError()
        {
            return BGEditorUtility.CatchException(() =>
            {
                ForEachPartitionField(NullableFields, partitionField =>
                {
                    switch (partitionField)
                    {
                        case BGFieldByteNullable fieldByteNullable:
                            Check(fieldByteNullable, byte.MaxValue);
                            break;
                        case BGFieldShortNullable fieldShortNullable:
                            Check(fieldShortNullable, short.MaxValue);
                            break;
                        case BGFieldIntNullable fieldIntNullable:
                            Check(fieldIntNullable, int.MaxValue);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(partitionField));
                    }
                });
            });
        }

        private static void Check<T>(BGField<T?> field, int maxValue) where T : struct
        {
            var count = field.Meta.CountEntities;
            for (var i = 0; i < count; i++)
            {
                var value = (T?)field.GetValue(i);
                if (value == null) continue;
                var intValue = (int)Convert.ChangeType(value.Value, typeof(int));
                if (intValue == maxValue)
                    throw new Exception($"Can not convert, because field {field.FullName} has a maximum value for type {typeof(T).FullName}, which is {maxValue}, entity # {i}." +
                                        $" It's not possible to keep existing data and create a valid reference, because the maximum value is already used ");
            }
        }

        private static void ConvertFields(HashSet<Type> hashSet)
        {
            var fieldsCount = 0;
            BGEditorUtility.CatchException(() =>
            {
                if (Application.isPlaying) throw new Exception("Exit playmode before running this script");
                ForEachPartitionField(hashSet, partitionField =>
                {
                    var converter = Factory.GetConverter(partitionField);

                    //field type not supported
                    if (converter == null) return;

                    converter.ConvertField(partitionField);

                    fieldsCount++;
                });
            });
            BGEditorUtility.ShowInfo(fieldsCount == 0 ? "No fields were found!" : $"Converted {fieldsCount} fields.");
        }

        private static void ForEachPartitionField(HashSet<Type> hashSet, Action<BGField> action)
        {
            BGRepo.I.ForEachMeta(meta =>
            {
                var partitionField = meta.GetField(BGAddonPartition.PartitionFieldName, false);
                //no field for partition
                if (partitionField == null) return;
                //filtered out
                if (hashSet != null && !hashSet.Contains(BGReplacementUtils.GetFieldType(partitionField))) return;
                action(partitionField);
            });
        }


        private class FieldConverterFactory
        {
            private readonly Dictionary<Type, FieldConverter> Type2Converter = new Dictionary<Type, FieldConverter>();

            internal FieldConverterFactory()
            {
                Register(new FieldConverterByteToNullableByte());
                Register(new FieldConverterShortToNullableShort());
                Register(new FieldConverterIntToNullableInt());
                Register(new FieldConverterNullableByteToByte());
                Register(new FieldConverterNullableShortToShort());
                Register(new FieldConverterNullableIntToInt());
            }

            private void Register(FieldConverter converter) => Type2Converter.Add(converter.FieldType, converter);
            internal FieldConverter GetConverter(BGField field) => BGUtil.Get(Type2Converter, BGReplacementUtils.GetFieldType(field));
        }

        private abstract class FieldConverter
        {
            public abstract Type FieldType { get; }

            public void ConvertField(BGField existingField)
            {
                RenameField(existingField);

                var newField = CreateNewField(existingField);

                Arrange(existingField, newField);

                //delete old field
                existingField.Delete();
            }

            private static void Arrange(BGField existingField, BGField newField)
            {
                //change field index
                var targetIndex = existingField.Index + 1;
                if (targetIndex < newField.Index)
                {
                    for (var i = newField.Index; i > targetIndex; i--) existingField.Meta.SwapFields(i, i - 1);
                }
            }

            protected abstract BGField CreateNewField(BGField existingField);

            private static void RenameField(BGField existingField)
            {
                //rename old partition field
                var baseName = existingField.Name;
                for (var i = 0; i < 1000; i++)
                {
                    try
                    {
                        existingField.Name = baseName + i;
                        break;
                    }
                    catch { }
                }
            }
        }

        private abstract class FieldConverter<T> : FieldConverter where T : struct
        {
            protected static BGField<T?> CopyData(BGField<T> existingField, BGField<T?> newField)
            {
                for (var i = 0; i < newField.Meta.CountEntities; i++)
                {
                    var oldValue = (int)Convert.ChangeType((T)existingField.GetValue(i), typeof(int));
                    //if old value is 0- then result value is null (default)
                    if (oldValue == 0) continue;

                    int newValue;
                    if (oldValue < 0) newValue = oldValue;
                    else newValue = oldValue - 1;
                    newField[i] = (T)Convert.ChangeType(newValue, typeof(T));
                }

                return newField;
            }

            protected static BGField<T> CopyData(BGField<T?> existingField, BGField<T> newField)
            {
                for (var i = 0; i < newField.Meta.CountEntities; i++)
                {
                    var value = (T?)existingField.GetValue(i);
                    int newValue;
                    if (value == null) newValue = 0;
                    else
                    {
                        var valueInt = (int)Convert.ChangeType(value.Value, typeof(int));
                        //do not touch negative values
                        if (valueInt < 0) newValue = valueInt;
                        else newValue = valueInt + 1;
                    }

                    newField[i] = (T)Convert.ChangeType(newValue, typeof(T));
                }

                return newField;
            }
        }

        private class FieldConverterByteToNullableByte : FieldConverter<byte>
        {
            public override Type FieldType => typeof(BGFieldByte);

            protected override BGField CreateNewField(BGField existingField) =>
                CopyData((BGField<byte>)existingField, new BGFieldByteNullable(existingField.Meta, BGAddonPartition.PartitionFieldName));
        }

        private class FieldConverterShortToNullableShort : FieldConverter<short>
        {
            public override Type FieldType => typeof(BGFieldShort);

            protected override BGField CreateNewField(BGField existingField) =>
                CopyData((BGField<short>)existingField, new BGFieldShortNullable(existingField.Meta, BGAddonPartition.PartitionFieldName));
        }

        private class FieldConverterIntToNullableInt : FieldConverter<int>
        {
            public override Type FieldType => typeof(BGFieldInt);
            protected override BGField CreateNewField(BGField existingField) => CopyData((BGField<int>)existingField, new BGFieldIntNullable(existingField.Meta, BGAddonPartition.PartitionFieldName));
        }

        private class FieldConverterNullableByteToByte : FieldConverter<byte>
        {
            public override Type FieldType => typeof(BGFieldByteNullable);
            protected override BGField CreateNewField(BGField existingField) => CopyData((BGField<byte?>)existingField, new BGFieldByte(existingField.Meta, BGAddonPartition.PartitionFieldName));
        }

        private class FieldConverterNullableShortToShort : FieldConverter<short>
        {
            public override Type FieldType => typeof(BGFieldShortNullable);
            protected override BGField CreateNewField(BGField existingField) => CopyData((BGField<short?>)existingField, new BGFieldShort(existingField.Meta, BGAddonPartition.PartitionFieldName));
        }

        private class FieldConverterNullableIntToInt : FieldConverter<int>
        {
            public override Type FieldType => typeof(BGFieldIntNullable);
            protected override BGField CreateNewField(BGField existingField) => CopyData((BGField<int?>)existingField, new BGFieldInt(existingField.Meta, BGAddonPartition.PartitionFieldName));
        }
    }
}