using System;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "byte", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerByte")]
    public abstract class BGFieldByteEB<T> : BGFieldAbstractStructEB<T, byte>, BGFieldByteContract where T : BGEntity
    {
        public override ushort TypeCode => BGFieldByte.CodeType;
        public override int ConstantSize => BGFieldByte.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldByte);
        
        public override bool CanBeUsedAsKey => true;
        
        //for existing
        protected BGFieldByteEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldByte.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldByte.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldByte.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldByte.ValueFromString(value));
     
        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            for (var i = 0; i < entitiesCount; i++) SetRawValue(entities[i], array[offset + i]);        
        }
    }
}