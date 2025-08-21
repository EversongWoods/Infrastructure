using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    //we can not optimize enum field for codegen using enum type because user can change enum type in settings 
    public abstract class BGFieldEnumAEB<T, TStoreType> : BGFieldAbstractDifferentStorageEB<T, Enum, TStoreType>, BGFieldEnumAContract<TStoreType>, BGFieldWithCustomConfigI
        where T : BGEntity where TStoreType : struct, IComparable, IConvertible, IFormattable
    {
        public abstract override int ConstantSize { get; }

        /// <inheritdoc/>
        public Type UnderlyingType => typeof(TStoreType);


        private Type enumType;
        private bool hasFlagsAttribute;

        /// <inheritdoc/>
        public Type EnumType
        {
            get => enumType;
            set
            {
                var error = BGFieldEnumA<TStoreType>.GetErrorForEnumType(value, UnderlyingType);
                if (!string.IsNullOrEmpty(error)) throw new BGException("Can not change enum Type:" + error);

                if (enumType == value) return;
                BGFieldEnumA<TStoreType>.TryToResolve(this, value, enumType);
                SetEnumType(value);
                events.MetaWasChanged(Meta);
            }
        }

        //for existing
        protected BGFieldEnumAEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Value
        //================================================================================================
        
        public void SetValue(T entity, ref TStoreType storeValue, TStoreType newStoreValue)
        {
            if (events.On)
            {
                if (Equals(storeValue, newStoreValue)) return;
                var value = StoredValueToEnum(storeValue);
                var newValue = StoredValueToEnum(newStoreValue);
                FireBeforeValueChanged(entity, value, newValue);
                storeValue = newStoreValue;
                FireValueChanged(entity, value, newValue);
            }
            else storeValue = newStoreValue;
        }
        
        /// <inheritdoc />
        public override Enum this[int entityIndex]
        {
            get => StoredValueToEnum(GetRawStoredValue(MetaTyped.GetEntityTyped(entityIndex)));
            set
            {
                var entity = MetaTyped.GetEntityTyped(entityIndex);
                if (events.On)
                {
                    var oldValue = StoredValueToEnum(GetRawStoredValue(entity));
                    if (Equals(oldValue, value)) return;
                    FireBeforeValueChanged(entity, oldValue, value);
                    SetRawStoredValue(entity, EnumToStoredValue(value));
                    FireValueChanged(entity, oldValue, value);
                }
                else SetRawStoredValue(entity, EnumToStoredValue(value));
            }
        }

        /// <summary>
        /// convert type value to enum 
        /// </summary>
        protected abstract Enum StoredValueToEnum(TStoreType value);

        /// <summary>
        /// convert enum to type value  
        /// </summary>
        protected abstract TStoreType EnumToStoredValue(Enum value);

        //================================================================================================
        //                                              Configuration
        //================================================================================================
        /// <inheritdoc />
        public override string ConfigToString() => JsonUtility.ToJson(new JsonConfig { EnumType = enumType.FullName });

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            var typeName = JsonUtility.FromJson<JsonConfig>(config).EnumType;
            SetEnumType(BGFieldEnumA<TStoreType>.GetEnumType(this, UnderlyingType, typeName));
        }

        [Serializable]
        private struct JsonConfig
        {
            public string EnumType;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(20);
            //version
            writer.AddInt(1);
            //toId
            writer.AddString(enumType.FullName);

            return writer.ToArray();
        }

        /// <inheritdoc />
        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                {
                    var typeName = reader.ReadString();
                    SetEnumType(BGFieldEnumA<TStoreType>.GetEnumType(this, UnderlyingType, typeName));
                    break;
                }
                default:
                {
                    throw new BGException("Unknown version: $", version);
                }
            }
        }

        //================================================================================================
        //                                              enum Type
        //================================================================================================
        private void SetEnumType(Type enumType)
        {
            this.enumType = enumType;
            hasFlagsAttribute = BGUtil.HasAttribute<FlagsAttribute>(this.enumType, true);
        }

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override string ToString(int entityIndex) => BGFieldEnumA<TStoreType>.ToString(this[entityIndex], EnumType, hasFlagsAttribute);

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value) => this[entityIndex] = BGFieldEnumA<TStoreType>.FromString(value, EnumType, hasFlagsAttribute);

        public abstract void FromBytes(BGBinaryBulkRequestStruct request);
    }
}