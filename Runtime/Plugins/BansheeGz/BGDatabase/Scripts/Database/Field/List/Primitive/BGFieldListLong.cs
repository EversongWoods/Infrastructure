/*
<copyright file="BGFieldListLong.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Field with list of longs value
    /// </summary>
    [FieldDescriptor(Name = "listLong", Folder = "List/Primitive", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerListLong")]
    public partial class BGFieldListLong : BGFieldCachedStructListA<long>
    {
        public const ushort CodeType = 18;

        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;

        /// <inheritdoc/>
        protected override int ValueSize => BGFieldLong.SizeOfTheValue;

        //for new field
        public BGFieldListLong(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        //for existing field
        internal BGFieldListLong(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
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
        protected override long ValueFromString(string value) => BGFieldLong.ValueFromString(value);

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldListLong(meta, id, name);

        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc/>
        protected override bool AreEqual(long myValue, long myValue2) => myValue == myValue2;
    }
}