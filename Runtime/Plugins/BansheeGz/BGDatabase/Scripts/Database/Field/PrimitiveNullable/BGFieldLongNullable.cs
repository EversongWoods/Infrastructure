/*
<copyright file="BGFieldLongNullable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// nullable long Field 
    /// </summary>
    [FieldDescriptor(Name = "long?", Folder = "Primitive Nullable", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerLongNullable")]
    public partial class BGFieldLongNullable : BGFieldCachedStructNullableA<long>
    {
        public const ushort CodeType = 41;

        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;

        /// <inheritdoc/>
        public override bool CanBeUsedAsKey => true;

        /// <inheritdoc/>
        protected override int ValueSize => BGFieldLong.SizeOfTheValue;

        //for new field
        public BGFieldLongNullable(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        //for existing field
        internal BGFieldLongNullable(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc/>
        protected override byte[] ValueToBytes(long value) => BGFieldLong.ValueToBytes(value);

        /// <inheritdoc/>
        protected override long ValueFromBytes(ArraySegment<byte> segment) => BGFieldLong.ValueFromBytes(segment);

        /// <inheritdoc/>
        protected override string ValueToString(long value) => BGFieldLong.ValueToString(value);

        /// <inheritdoc/>
        protected override long? ValueFromString(string value)
        {
            try
            {
                return BGFieldLong.ValueFromString(value);
            }
            catch
            {
                return null;
            }
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldLongNullable(meta, id, name);
    }
}