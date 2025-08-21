using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "quaternion", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerQuaternion")]
    public abstract class BGFieldQuaternionEB<T> : BGFieldAbstractStructEB<T, Quaternion>, BGFieldQuaternionContract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldQuaternion.CodeType;
        public override int ConstantSize => BGFieldQuaternion.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldQuaternion);
        
        //for existing
        protected BGFieldQuaternionEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldQuaternion.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldQuaternion.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldQuaternion.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldQuaternion.ValueFromString(value));
     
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
                    var startIndex = offset + (BGFieldQuaternion.SizeOfTheValue * i);
                    SetRawValue(entities[i], new Quaternion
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
                for (var i = 0; i < entitiesCount; i++) FromBytes(i, new ArraySegment<byte>(array, offset + (BGFieldQuaternion.SizeOfTheValue * i), BGFieldQuaternion.SizeOfTheValue));
            }
        }
    }
}