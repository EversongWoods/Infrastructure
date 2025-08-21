using System;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "bool", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerBool")]
    public abstract class BGFieldBoolEB<T> : BGFieldAbstractStructEB<T, bool>, BGFieldBoolContract where T : BGEntity
    {
        public override ushort TypeCode => BGFieldBool.CodeType;
        public override int ConstantSize => BGFieldBool.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldBool);
        
        public override bool CanBeUsedAsKey => true;
        
        //for existing
        protected BGFieldBoolEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldBool.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldBool.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldBool.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldBool.ValueFromString(value));
     
        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            for (var i = 0; i < entitiesCount; i++) SetRawValue(entities[i], array[offset + i] != 0);
        }
    }
}