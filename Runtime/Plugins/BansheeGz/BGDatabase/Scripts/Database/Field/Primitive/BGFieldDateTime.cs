/*
<copyright file="BGFieldDateTime.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Globalization;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// datetime Field 
    /// </summary>
    [FieldDescriptor(Name = "dateTime", Folder = "Primitive", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerDateTime")]
    public class BGFieldDateTime : BGFieldCachedStructA<DateTime>, BGFieldDateTimeContract
    {
        public const ushort CodeType = 111;
        public const string DefaultFormat = "MM/dd/yyyy HH:mm:ss.fffffff";

        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;

        public const int SizeOfTheValue = 8;

        private string customFormat;

        //================================================================================================
        //                                              Properties
        //================================================================================================
        /// <inheritdoc/>
        protected override int ValueSize => SizeOfTheValue;

        /// <inheritdoc/>
        public override bool CanBeUsedAsKey => true;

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

        //================================================================================================
        //                                              Constructors
        //================================================================================================
        //for new field
        public BGFieldDateTime(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        //for existing field
        internal BGFieldDateTime(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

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

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex) => ValueToBytes(this[entityIndex]);

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment) =>
            this[entityIndex] = DateTime.FromBinary(BGFieldLong.ValueFromBytes(segment));

        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestStruct request)
        {
            var array = request.Array;
            var offset = request.Offset;
            var entitiesCount = request.EntitiesCount;
            for (var i = 0; i < entitiesCount; i++)
                StoreItems[i] = DateTime.FromBinary(BGFieldLong.ValueFromBytes(new ArraySegment<byte>(array, offset + (SizeOfTheValue * i), SizeOfTheValue)));
        }

        /// <inheritdoc />
        public override string ToString(int entityIndex)
        {
            var value = this[entityIndex];
            if(string.IsNullOrEmpty(customFormat)) return ValueToString(value);
            return value.ToString(customFormat, CultureInfo.InvariantCulture);
        }

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value)
        {
            DateTime dateTime;
            if(string.IsNullOrEmpty(value)) dateTime = new DateTime();
            else
            {
                if(string.IsNullOrEmpty(customFormat)) dateTime = ValueFromString(value);
                else dateTime = DateTime.ParseExact(value, customFormat, CultureInfo.InvariantCulture);
            }
            this[entityIndex] = dateTime;
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldDateTime(meta, id, name);


        //================================================================================================
        //                                              Static
        //================================================================================================

        public static byte[] ValueToBytes(DateTime value) => BGFieldLong.ValueToBytes(value.ToBinary());

        public static DateTime ValueFromBytes(ArraySegment<byte> segment)
        {
            if (segment.Count != SizeOfTheValue) return new DateTime();
            return DateTime.FromBinary(BGFieldLong.ValueFromBytes(segment));
        }

        public static string ValueToString(DateTime value) => value.ToString(DefaultFormat, CultureInfo.InvariantCulture);

        public static DateTime ValueFromString(string value)
        {
            if (string.IsNullOrEmpty(value)) return new DateTime();
            return DateTime.ParseExact(value, DefaultFormat, CultureInfo.InvariantCulture);
        }
    }
}