using System;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "enumByte", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerEnumByte")]
    public abstract class BGFieldEnumByteEB<T, TV> : BGFieldEnumAEB<T, byte>, BGFieldEnumByteContract
        where T : BGEntity where TV : struct, Enum
    {
        public override ushort TypeCode => BGFieldEnumByte.CodeType;
        public override Type ReplacementForField => typeof(BGFieldEnumByte);
        public override int ConstantSize => BGFieldByte.SizeOfTheValue;

        protected BGFieldEnumByteEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name)
        {
        }
        
        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc/>
        protected override Enum StoredValueToEnum(byte value) => (Enum)Enum.ToObject(EnumType, value);

        /// <inheritdoc/>
        protected override byte EnumToStoredValue(Enum value) => Convert.ToByte(value);
        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex) => new[] { GetStoredValue(entityIndex) };

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count != BGFieldByte.SizeOfTheValue) ClearValueNoEvent(entityIndex);
            else
            {
                var array = segment.Array;
                var offset = segment.Offset;
                var result = array[offset];
                SetStoredValue(entityIndex, result);
            }
        }
        
        /// <inheritdoc />
        public override void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            for (var i = 0; i < entitiesCount; i++) SetRawStoredValue(entities[i], array[offset + i]);
        }
        
    }
}