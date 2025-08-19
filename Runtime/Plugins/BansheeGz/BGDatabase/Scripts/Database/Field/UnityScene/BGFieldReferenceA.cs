/*
<copyright file="BGFieldReferenceA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// abstract Field for referencing object(s) from unity scene 
    /// </summary>
    public abstract partial class BGFieldReferenceA<T> : BGFieldCachedA<T, BGId>, BGSceneObjectReferenceI
    {
        private const int Size = 16;

        /// <inheritdoc />
        public override int ConstantSize => Size;

        /// <inheritdoc />
        public override bool StoredValueIsTheSameAsValueType => false;


        protected BGFieldReferenceA(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        protected BGFieldReferenceA(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }


        //================================================================================================
        //                                              Synchronization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex) => GetStoredValue(entityIndex).ToByteArray();

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => Store[entityIndex] = new BGId(segment.Array, segment.Offset);

        /// <inheritdoc />
        public override string ToString(int entityIndex) => GetStoredValue(entityIndex).ToString();

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value) => Store[entityIndex] = new BGId(value);
    }
}