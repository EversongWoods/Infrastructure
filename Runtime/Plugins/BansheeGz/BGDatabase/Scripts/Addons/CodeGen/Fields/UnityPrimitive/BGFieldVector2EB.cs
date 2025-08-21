using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "vector2", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerVector2")]
    public abstract class BGFieldVector2EB<T> : BGFieldAbstractStructEB<T, Vector2>, BGFieldVector2Contract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldVector2.CodeType;
        public override int ConstantSize => BGFieldVector2.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldVector2);
        
        //for existing
        protected BGFieldVector2EB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldVector2.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldVector2.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldVector2.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldVector2.ValueFromString(value));
     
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
                    var startIndex = offset + (BGFieldVector2.SizeOfTheValue * i);
                    SetRawValue(entities[i], new Vector2
                    (
                        BitConverter.ToSingle(array, startIndex),
                        BitConverter.ToSingle(array, startIndex + 4)
                    ));
                }
            }
            else
            {
                for (var i = 0; i < entitiesCount; i++) FromBytes(i, new ArraySegment<byte>(array, offset + (BGFieldVector2.SizeOfTheValue * i), BGFieldVector2.SizeOfTheValue));
            }
        }
    }
}