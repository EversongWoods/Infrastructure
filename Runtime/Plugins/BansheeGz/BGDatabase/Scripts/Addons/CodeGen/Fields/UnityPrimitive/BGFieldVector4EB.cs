using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "vector4", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerVector4")]
    public abstract class BGFieldVector4EB<T> : BGFieldAbstractStructEB<T, Vector4>, BGFieldVector4Contract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldVector4.CodeType;
        public override int ConstantSize => BGFieldVector4.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldVector4);
        
        //for existing
        protected BGFieldVector4EB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldVector4.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldVector4.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldVector4.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldVector4.ValueFromString(value));
     
        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            if (BitConverter.IsLittleEndian)
            {
                for (var i = 0; i < entitiesCount; i++)
                {
                    var startIndex = offset + (BGFieldVector4.SizeOfTheValue * i);
                    SetRawValue(entities[i], new Vector4
                    (
                        BitConverter.ToSingle(array, startIndex),
                        BitConverter.ToSingle(array, startIndex + 4),
                        BitConverter.ToSingle(array, startIndex + 8),
                        BitConverter.ToSingle(array, startIndex + 12)
                    ));
                }
            }
            else
            {
                for (var i = 0; i < entitiesCount; i++) FromBytes(i, new ArraySegment<byte>(array, offset + (BGFieldVector4.SizeOfTheValue * i), BGFieldVector4.SizeOfTheValue));
            }
        }
    }
}