using System;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "decimal", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerDecimal")]
    public abstract class BGFieldDecimalEB<T> : BGFieldAbstractStructEB<T, decimal>, BGFieldDecimalContract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldDecimal.CodeType;
        public override int ConstantSize => BGFieldDecimal.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldDecimal);
        
        public override bool CanBeUsedAsKey => true;
        
        //for existing
        protected BGFieldDecimalEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldDecimal.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldDecimal.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldDecimal.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldDecimal.ValueFromString(value));
     
        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            var intValues = new int[4];
            for (var i = 0; i < entitiesCount; i++)
            {
                var startIndex = offset + (ConstantSize * i);

                intValues[0] = (array[startIndex + 3] << 24) | (array[startIndex + 2] << 16) | (array[startIndex + 1] << 8) | array[startIndex];
                intValues[1] = (array[startIndex + 7] << 24) | (array[startIndex + 6] << 16) | (array[startIndex + 5] << 8) | array[startIndex + 4];
                intValues[2] = (array[startIndex + 11] << 24) | (array[startIndex + 10] << 16) | (array[startIndex + 9] << 8) | array[startIndex + 8];
                intValues[3] = (array[startIndex + 15] << 24) | (array[startIndex + 14] << 16) | (array[startIndex + 13] << 8) | array[startIndex + 12];
                SetRawValue(entities[i], new decimal(intValues));
            }
        }
    }
}