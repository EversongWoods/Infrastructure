/*
<copyright file="BGFieldBigInteger.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Field for entity name
    /// </summary>
    [FieldDescriptor(Name = "Reactor", Folder = "Special", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerReactor")]
    public class BGFieldReactor : BGFieldCachedClassA<string>
    {
        private static readonly BGBinaryWriter Writer = new BGBinaryWriter(1024);
        private static readonly BGBinaryReader Reader = new BGBinaryReader(null);

        public BGFieldReactor(BGMetaEntity meta, string name) : base(meta, name)
        {

        }

        private BGFieldReactor(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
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
            var resultArray = Encoding.UTF8.GetBytes(result);
            Writer.AddByteArray(resultArray);
            return Writer.ToArray();
        }

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            Reader.Reset(segment);
            var array = BGUtil.ToArray(Reader.ReadByteArray());
            if (array == null || array.Length == 0)
                ClearValueNoEvent(entityIndex);
            else
                this[entityIndex] = Encoding.UTF8.GetString(array);

            Reader.Dispose();
        }

        /// <inheritdoc />
        public override string ToString(int entityIndex) => this[entityIndex];

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value)) ClearValueNoEvent(entityIndex);
            else
                this[entityIndex] = value;
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory()
        {
            return (meta, id, name) => new BGFieldReactor(meta, id, name);
        }
    }
}