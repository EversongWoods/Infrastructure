using System;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "double", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerDouble")]
    public abstract class BGFieldDoubleEB<T> : BGFieldAbstractStructEB<T, double>, BGFieldDoubleContract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldDouble.CodeType;
        public override int ConstantSize => BGFieldDouble.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldDouble);
        
        //for existing
        protected BGFieldDoubleEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldDouble.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldDouble.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldDouble.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldDouble.ValueFromString(value));
     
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
                    var startIndex = offset + (BGFieldDouble.SizeOfTheValue * i);
                    SetRawValue(entities[i], BitConverter.ToDouble(array, startIndex));
                }                
            }
            else
            {
                for (var i = 0; i < entitiesCount; i++) FromBytes(i, new ArraySegment<byte>(array, offset + (BGFieldDouble.SizeOfTheValue * i), BGFieldDouble.SizeOfTheValue));
            }
        }
    }
}