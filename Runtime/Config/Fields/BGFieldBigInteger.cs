/*
<copyright file="BGFieldBigInteger.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using System.Globalization;
using System.Numerics;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Field for entity name
    /// </summary>
    [FieldDescriptor(Name = "bigInteger", Folder = "Special", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerBigInteger")]
    public class BGFieldBigInteger : BGFieldCachedStructA<BigInteger>
    {
        private static readonly BGBinaryWriter Writer = new BGBinaryWriter(1024);
        private static readonly BGBinaryReader Reader = new BGBinaryReader(null);

        protected override int ValueSize
        {
            get { return 0; }
        }


        public BGFieldBigInteger(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        private BGFieldBigInteger(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex)
        {
            Writer.Clear();
            var result = this[entityIndex];
            var resultArray = result.ToByteArray();
            Writer.AddByteArray(resultArray);
            return Writer.ToArray();
        }

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            Reader.Reset(segment);
            var array = BGUtil.ToArray(Reader.ReadByteArray());
            if (array == null || array.Length == 0) ClearValueNoEvent(entityIndex);
            else
            {
                this[entityIndex] = new BigInteger(array);
            }

            Reader.Dispose();
        }

        /// <inheritdoc />
        public override string ToString(int entityIndex)
        {
            var result = this[entityIndex];
            return result.ToString(CultureInfo.InvariantCulture);
        }

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value)) ClearValueNoEvent(entityIndex);
            else
            {
                BigInteger result;
                if (!BigInteger.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out result)) ClearValueNoEvent(entityIndex);
                else this[entityIndex] = result;
            }
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory()
        {
            return (meta, id, name) => new BGFieldBigInteger(meta, id, name);
        }
    }
}