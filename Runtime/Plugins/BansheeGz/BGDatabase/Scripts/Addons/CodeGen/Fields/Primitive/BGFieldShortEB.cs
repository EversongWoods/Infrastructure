using System;

namespace Origine.BGDatabase
{
    [BGField.FieldDescriptor(Name = "short", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerShort")]
    public abstract class BGFieldShortEB<T> : BGFieldAbstractStructEB<T, short>, BGFieldShortContract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldShort.CodeType;
        public override int ConstantSize => BGFieldShort.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldShort);
        public override bool CanBeUsedAsKey => true;
        
        //for existing
        protected BGFieldShortEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldShort.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldShort.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldShort.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldShort.ValueFromString(value));
     
        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            for (var i = 0; i < entitiesCount; i++)
            {
                var startIndex = offset + (BGFieldShort.SizeOfTheValue * i);
                SetRawValue(entities[i], (short)((array[startIndex + 1] << 8) | array[startIndex]));
            }
        }
    }
}