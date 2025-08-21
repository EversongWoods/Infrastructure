using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "color", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerColor")]
    public abstract class BGFieldColorEB<T> : BGFieldAbstractStructEB<T, Color>, BGFieldColorContract  where T : BGEntity
    {
        public override ushort TypeCode => BGFieldColor.CodeType;
        public override int ConstantSize => BGFieldColor.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldColor);
        
        //for existing
        protected BGFieldColorEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}

        public override byte[] ToBytes(int entityIndex) => BGFieldColor.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldColor.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldColor.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldColor.ValueFromString(value));
     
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
                    var startIndex = offset + (BGFieldColor.SizeOfTheValue * i);
                    SetRawValue(entities[i], new Color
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
                for (var i = 0; i < entitiesCount; i++) FromBytes(i, new ArraySegment<byte>(array, offset + (BGFieldColor.SizeOfTheValue * i), BGFieldColor.SizeOfTheValue));
            }

        }
    }
}