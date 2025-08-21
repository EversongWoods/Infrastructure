using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "dateTime", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerDateTime")]
    public abstract class BGFieldDateTimeEB<T> : BGFieldAbstractStructEB<T, DateTime>, BGFieldDateTimeContract where T : BGEntity
    {
        public override ushort TypeCode => BGFieldDateTime.CodeType;
        public override int ConstantSize => BGFieldDateTime.SizeOfTheValue;
        public override Type ReplacementForField => typeof(BGFieldDateTime);

        public override bool CanBeUsedAsKey => true;
        private string customFormat;

        public string CustomFormat
        {
            get => customFormat;
            set
            {
                if (customFormat == value) return;
                customFormat = value;
                events.MetaWasChanged(Meta);
            }
        }
        //for existing
        protected BGFieldDateTimeEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name){}
        
        //================================================================================================
        //                                              Configuration
        //================================================================================================
        /// <inheritdoc />
        public override string ConfigToString() => JsonUtility.ToJson(new JsonConfig { CustomFormat = customFormat });

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            customFormat = null;
            if (string.IsNullOrEmpty(config)) return;
            customFormat = JsonUtility.FromJson<JsonConfig>(config).CustomFormat;
        }

        [Serializable]
        private struct JsonConfig
        {
            public string CustomFormat;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(20);
            //version
            writer.AddInt(1);
            //custom string format
            writer.AddString(customFormat);

            return writer.ToArray();
        }

        /// <inheritdoc />
        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
            //hashtable value field fails here
            if (config == null || config.Array == null || config.Array.Length == 0) return;
            
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                {
                    customFormat = reader.ReadString();
                    break;
                }
                default:
                {
                    throw new BGException("Unknown version: $", version);
                }
            }
        }

        public override byte[] ToBytes(int entityIndex) => BGFieldDateTime.ValueToBytes(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldDateTime.ValueFromBytes(segment));

        public override string ToString(int entityIndex) => BGFieldDateTime.ValueToString(GetRawValue(MetaTyped.GetEntityTyped(entityIndex)));

        public override void FromString(int entityIndex, string value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), BGFieldDateTime.ValueFromString(value));
     
        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var entities = MetaTyped.RawArrayTyped;
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            for (var i = 0; i < entitiesCount; i++)
                SetRawValue(entities[i], DateTime.FromBinary(BGFieldLong.ValueFromBytes(
                    new ArraySegment<byte>(array, offset + (BGFieldDateTime.SizeOfTheValue * i), BGFieldDateTime.SizeOfTheValue))));
        }
    }
}