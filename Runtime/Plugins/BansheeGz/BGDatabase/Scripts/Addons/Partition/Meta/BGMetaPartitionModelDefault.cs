/*
<copyright file="BGMetaPartitionModelDefault.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Default table partitioning model
    /// </summary>
    public class BGMetaPartitionModelDefault : BGMetaPartitionModelA, BGMetaPartitionModelA.FieldOwner
    {
        private readonly BGPartitionFieldTypeEnum fieldType;
        private readonly BGField field;

        public BGPartitionFieldTypeEnum FieldType => fieldType;

        public BGField Field => field;

        public BGMetaPartitionModelDefault(BGField field) : base(field.Meta)
        {
            this.field = field;
            switch (field)
            {
                case BGFieldByteContract _:
                    fieldType = BGPartitionFieldTypeEnum.Byte;
                    break;
                case BGFieldShortContract _:
                    fieldType = BGPartitionFieldTypeEnum.Short;
                    break;
                case BGFieldIntContract _:
                    fieldType = BGPartitionFieldTypeEnum.Int;
                    break;
                case BGFieldByteNullable _:
                    fieldType = BGPartitionFieldTypeEnum.NullableByte;
                    break;
                case BGFieldShortNullable _:
                    fieldType = BGPartitionFieldTypeEnum.NullableShort;
                    break;
                case BGFieldIntNullable _:
                    fieldType = BGPartitionFieldTypeEnum.NullableInt;
                    break;
                case BGFieldRelationSingleContract _:
                    fieldType = BGPartitionFieldTypeEnum.Relation;
                    break;
            }
        }

        /// <inheritdoc />
        public override int? GetPartitionIndex(BGEntity entity)
        {
            switch (fieldType)
            {
                case BGPartitionFieldTypeEnum.Relation:
                {
                    var value = ((BGFieldRelationSingleContract)field)[entity.Index];
                    return value?.Index;
                }
                case BGPartitionFieldTypeEnum.Byte:
                {
                    var value = ((BGFieldByteContract)field)[entity.Index];
                    if (value == 0) return null;
                    return (int)value - 1;
                }
                case BGPartitionFieldTypeEnum.Short:
                {
                    var value = ((BGFieldShortContract)field)[entity.Index];
                    if (value == 0) return null;
                    return (int)value - 1;
                }
                case BGPartitionFieldTypeEnum.Int:
                {
                    var value = ((BGFieldIntContract)field)[entity];
                    if (value == 0) return null;
                    return value - 1;
                }
                case BGPartitionFieldTypeEnum.NullableByte:
                {
                    var value = ((BGFieldByteNullable)field)[entity.Index];
                    if (value == null) return null;
                    return (int)value;
                }
                case BGPartitionFieldTypeEnum.NullableShort:
                {
                    var value = ((BGFieldShortNullable)field)[entity.Index];
                    if (value == null) return null;
                    return (int)value;
                }
                case BGPartitionFieldTypeEnum.NullableInt:
                {
                    var value = ((BGFieldIntNullable)field)[entity.Index];
                    if (value == null) return null;
                    return value;
                }
                default:
                    throw new ArgumentOutOfRangeException(nameof(fieldType));
            }
        }
    }
}