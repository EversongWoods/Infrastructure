using System;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "float", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerFloat")]
    public abstract class BGFieldFloatEB<T> : BGFieldAbstractStructEB<T, float>, BGFieldFloatContract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldFloat.CodeType;
        public override int ConstantSize => BGFieldFloat.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldFloat);
        
        //for existing
        protected BGFieldFloatEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldFloat.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldFloat.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldFloat.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldFloat.ValueFromString(value));
     
        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            if (BitConverter.IsLittleEndian)
            {
                var entities = MetaTyped.RawArrayTyped;
                for (var i = 0; i < entitiesCount; i++)
                {
                    var startIndex = offset + (BGFieldFloat.SizeOfTheValue * i);
                    SetRawValue(entities[i], BitConverter.ToSingle(array, startIndex));
                }
            }
            else
            {
                for (var i = 0; i < entitiesCount; i++) FromBytes(i, new ArraySegment<byte>(array, offset + (BGFieldFloat.SizeOfTheValue * i), BGFieldFloat.SizeOfTheValue));
            }  
        }
    }
}