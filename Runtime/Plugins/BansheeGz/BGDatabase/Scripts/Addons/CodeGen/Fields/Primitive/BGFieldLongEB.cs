using System;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "long", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerLong")]
    public abstract class BGFieldLongEB<T> : BGFieldAbstractStructEB<T, long>, BGFieldLongContract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldLong.CodeType;
        public override int ConstantSize => BGFieldLong.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldLong);
        public override bool CanBeUsedAsKey => true;
        
        //for existing
        protected BGFieldLongEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldLong.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldLong.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldLong.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldLong.ValueFromString(value));
     
        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            for (var i = 0; i < entitiesCount; i++)
            {
                var startIndex = offset + (BGFieldLong.SizeOfTheValue * i);
                SetRawValue(entities[i], ((long)array[startIndex + 7] << 56) | ((long)array[startIndex + 6] << 48) | ((long)array[startIndex + 5] << 40) | ((long)array[startIndex + 4] << 32) |
                                   ((long)array[startIndex + 3] << 24) | ((long)array[startIndex + 2] << 16) | ((long)array[startIndex + 1] << 8) | (long)array[startIndex]);
            }
        }
    }
}