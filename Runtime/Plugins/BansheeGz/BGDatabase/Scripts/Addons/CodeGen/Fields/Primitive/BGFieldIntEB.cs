using System;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "int", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerInt")]
    public abstract class BGFieldIntEB<T> : BGFieldAbstractStructEB<T, int>, BGFieldIntContract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldInt.CodeType;
        public override int ConstantSize => BGFieldInt.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldInt);
        public override bool CanBeUsedAsKey => true;
        
        //for existing
        protected BGFieldIntEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}
        
        public override byte[] ToBytes(int entityIndex) => BGFieldInt.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldInt.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldInt.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldInt.ValueFromString(value));
     
        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            for (var i = 0; i < entitiesCount; i++)
            {
                var startIndex = offset + (BGFieldInt.SizeOfTheValue * i);
                SetRawValue(entities[i], (array[startIndex + 3] << 24) | (array[startIndex + 2] << 16) | (array[startIndex + 1] << 8) | array[startIndex]);
            }
        }
    }
}