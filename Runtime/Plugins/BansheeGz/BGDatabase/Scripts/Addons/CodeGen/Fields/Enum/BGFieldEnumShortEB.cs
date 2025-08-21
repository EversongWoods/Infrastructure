using System;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "enumShort", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerEnumShort")]
    public abstract class BGFieldEnumShortEB<T, TV> : BGFieldEnumAEB<T, short>, BGFieldEnumShortContract 
        where T : BGEntity where TV : struct, Enum
    {
        public override ushort TypeCode => BGFieldEnumShort.CodeType;
        public override Type ReplacementForField => typeof(BGFieldEnumShort);
        public override int ConstantSize => BGFieldShort.SizeOfTheValue;

        protected BGFieldEnumShortEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name)
        {
        }
        
        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc/>
        protected override Enum StoredValueToEnum(short value) => (Enum)Enum.ToObject(EnumType, value);

        /// <inheritdoc/>
        protected override short EnumToStoredValue(Enum value) => Convert.ToInt16(value);
        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex)
        {
            var value = GetStoredValue(entityIndex);
            var array = new byte[BGFieldShort.SizeOfTheValue];
            array[0] = (byte)(value & 255);
            array[1] = (byte)(value >> 8);
            return array;
        }

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count != BGFieldShort.SizeOfTheValue) ClearValueNoEvent(entityIndex);
            else
            {
                var array = segment.Array;
                var offset = segment.Offset;
                var value = (short)((array[offset + 1] << 8) + array[offset]);
                SetStoredValue(entityIndex, value);
            }
        }
        
        /// <inheritdoc />
        public override void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            for (var i = 0; i < entitiesCount; i++)
            {
                var startIndex = offset + (BGFieldShort.SizeOfTheValue * i);
                SetRawStoredValue(entities[i], (short)((array[startIndex + 1] << 8) | array[startIndex]));
            }
        }
    }
}