using System;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "enum", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerEnum")]
    public abstract class BGFieldEnumEB<T, TV> : BGFieldEnumAEB<T, int>, BGFieldEnumContract 
        where T : BGEntity where TV : struct, Enum
    {
        public override ushort TypeCode => BGFieldEnum.CodeType;
        public override Type ReplacementForField => typeof(BGFieldEnum);
        public override int ConstantSize => BGFieldInt.SizeOfTheValue;

        protected BGFieldEnumEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name)
        {
        }
       
        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc/>
        protected override Enum StoredValueToEnum(int value) => (Enum)Enum.ToObject(EnumType, value);

        /// <inheritdoc/>
        protected override int EnumToStoredValue(Enum value) => Convert.ToInt32(value);
        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex) => BGFieldInt.ValueToBytes(GetStoredValue(entityIndex));

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count != BGFieldInt.SizeOfTheValue) ClearValueNoEvent(entityIndex);
            else SetStoredValue(entityIndex, BGFieldInt.ValueFromBytes(segment));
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
                var startIndex = offset + (BGFieldInt.SizeOfTheValue * i);
                SetRawStoredValue(entities[i], (array[startIndex + 3] << 24) | (array[startIndex + 2] << 16) | (array[startIndex + 1] << 8) | array[startIndex]);
            }
        }
        
    }
}