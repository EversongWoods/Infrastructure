using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "vector3", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerVector3")]
    public abstract class BGFieldVector3EB<T> : BGFieldAbstractStructEB<T, Vector3>, BGFieldVector3Contract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldVector3.CodeType;
        public override int ConstantSize => BGFieldVector3.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldVector3);
        
        //for existing
        protected BGFieldVector3EB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldVector3.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldVector3.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldVector3.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldVector3.ValueFromString(value));
     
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
                    var startIndex = offset + (BGFieldVector3.SizeOfTheValue * i);
                    SetRawValue(entities[i], new Vector3
                    (
                        BitConverter.ToSingle(array, startIndex),
                        BitConverter.ToSingle(array, startIndex + 4),
                        BitConverter.ToSingle(array, startIndex + 8)
                    ));
                }
            }
            else
            {
                for (var i = 0; i < entitiesCount; i++) FromBytes(i, new ArraySegment<byte>(array, offset + (BGFieldVector3.SizeOfTheValue * i), BGFieldVector3.SizeOfTheValue));
            }
        }
    }
}