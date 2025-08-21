/*
<copyright file="BGFieldEnumA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Text;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// abstract class for enum
    /// T is enum type
    /// </summary>
    public abstract class BGFieldEnumA<T> : BGFieldCachedA<Enum, T>, BGFieldEnumAContract<T>, BGFieldWithCustomConfigI
        where T : struct, IComparable, IConvertible, IFormattable
    {
        //================================================================================================
        //                                              Fields
        //================================================================================================

        /// <inheritdoc />
        public override int ConstantSize => ValueSize;

        /// <summary>
        /// enum value size in bytes
        /// </summary>
        protected abstract int ValueSize { get; }

        /// <inheritdoc/>
        public override bool CanBeUsedAsKey => true;


        protected Enum DefaultEnumValue => Activator.CreateInstance(EnumType) as Enum;

        /// <inheritdoc/>
        public Type UnderlyingType => typeof(T);

        private Type enumType;
        private bool hasFlagsAttribute;

        /// <inheritdoc/>
        public Type EnumType
        {
            get => enumType;
            set
            {
                var error = GetErrorForEnumType(value, UnderlyingType);
                if (!string.IsNullOrEmpty(error)) throw new BGException("Can not change enum Type:" + error);

                if (enumType == value) return;
                TryToResolve(this, value, enumType);
                SetEnumType(value);
                events.MetaWasChanged(Meta);
            }
        }


        //================================================================================================
        //                                              Constructors
        //================================================================================================

        protected BGFieldEnumA(BGMetaEntity meta, string name, Type enumType) : base(meta, name)
        {
            var error = GetErrorForEnumType(enumType, UnderlyingType);
            if (!string.IsNullOrEmpty(error))
            {
                Meta.Unregister(this);
                throw new BGException(error);
            }

            SetEnumType(enumType);
        }

        protected BGFieldEnumA(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc />
        public override Enum this[int entityIndex]
        {
            get
            {
                //micro-optimization code copied from base class
                if (entityIndex >= StoreCount) ThrowIndexOutOfBoundOnRead(this, entityIndex);
                var storeValue = StoreItems[entityIndex];
                return StoredValueToEnum(storeValue);
            }
            set
            {
                var newStoredValue = EnumToStoredValue(value);
                if (events.On)
                {
                    var oldValue = this[entityIndex];
                    // if (EqualityComparer<T>.Default.Equals(Store[entityIndex], newStoredValue)) return;
                    if (Equals(oldValue, value)) return;
                    var entity = Meta[entityIndex];
                    FireBeforeValueChanged(entity, oldValue, value);
                    StoreSet(entityIndex, newStoredValue);
                    FireValueChanged(entity, oldValue, value);
                }
                else StoreSet(entityIndex, newStoredValue);
            }
        }

        /// <summary>
        /// convert type value to enum 
        /// </summary>
        protected abstract Enum StoredValueToEnum(T value);

        /// <summary>
        /// convert enum to type value  
        /// </summary>
        protected abstract T EnumToStoredValue(Enum value);

        //================================================================================================
        //                                              Configuration
        //================================================================================================
        /// <inheritdoc />
        public override string ConfigToString() => JsonUtility.ToJson(new JsonConfig { EnumType = enumType.FullName });

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            var typeName = JsonUtility.FromJson<JsonConfig>(config).EnumType;
            SetEnumType(GetEnumType(this, UnderlyingType, typeName));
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
                    SetEnumType(GetEnumType(this, UnderlyingType, typeName));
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
        public abstract void FromBytes(BGBinaryBulkRequestStruct request);

        /// <inheritdoc />
        public override string ToString(int entityIndex) => ToString(this[entityIndex], EnumType, hasFlagsAttribute);

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value) => this[entityIndex] = FromString(value, EnumType, hasFlagsAttribute);

        internal static string ToString(Enum enumValue, Type EnumType, bool hasFlagsAttribute)
        {
            if (!hasFlagsAttribute) return Enum.GetName(EnumType, enumValue);

            //with Flags attribute
            var value = Convert.ToInt32(enumValue);
            //no value
            if (value == 0)
            {
                //try to find constant with 0 value
                var values = Enum.GetValues(EnumType);
                for (var i = 0; i < values.Length; i++)
                {
                    var enumConstant = values.GetValue(i);
                    if (Convert.ToInt32(enumConstant) == 0) return Enum.GetName(EnumType, enumConstant);
                }

                return null;
            }

            // has value
            {
                var values = Enum.GetValues(EnumType);
                var result = new StringBuilder();
                for (var i = 0; i < values.Length; i++)
                {
                    var enumConstant = values.GetValue(i);
                    if ((value & Convert.ToInt32(enumConstant)) == 0) continue;

                    if (result.Length > 0) result.Append(AA);
                    result.Append(Enum.GetName(EnumType, enumConstant));
                }

                return result.ToString();
            }
        }

        
        internal static Enum FromString(string value, Type enumType, bool hasFlagsAttribute)
        {
            if (string.IsNullOrEmpty(value)) return default;
            if (enumType == null) throw new BGException("Enum type is null!");
            if (!hasFlagsAttribute)
            {
                if (!Enum.IsDefined(enumType, value)) throw new BGException("Invalid enum value $ for enum $", value, enumType.FullName);
                return (Enum)Enum.Parse(enumType, value);
            }

            var values = value.Split(AA, StringSplitOptions.RemoveEmptyEntries);
            var result = 0;
            foreach (var itemValue in values)
            {
                if (!Enum.IsDefined(enumType, itemValue)) throw new BGException("Invalid enum value $ for enum $", itemValue, enumType.FullName);
                result |= Convert.ToInt32(Enum.Parse(enumType, itemValue));
            }
            return (Enum)Enum.Parse(enumType, "" + result);
        }

        //================================================================================================
        //                                              enum Type
        //================================================================================================
        private void SetEnumType(Type enumType)
        {
            this.enumType = enumType;
            hasFlagsAttribute = BGUtil.HasAttribute<FlagsAttribute>(this.enumType, true);
        }

        private static BGEnumTypeNameMapper Mapper
        {
            get
            {
                var type = BGUtil.GetType("Origine.BGDatabase.Editor.BGEnumTypeNameMapperDefault");
                if (type == null) return null;
                return Activator.CreateInstance(type) as BGEnumTypeNameMapper;
            }
        }

        /// <summary>
        /// Method tries to load C# enum type from provided type name 
        /// </summary>
        public static Type GetEnumType(BGField field, Type underlyingType, string typeName)
        {
            var finalType = typeName;
            if (string.IsNullOrEmpty(finalType)) throw new BGException("Can not deserialize field $: enum type is not set!", field.FullName);
            var enumType = BGUtil.GetType(finalType);
            if (enumType == null)
            {
                var mapper = Mapper;
                var mappedType = mapper?.Map(finalType);
                if (mappedType != null)
                {
                    finalType = mappedType;
                    enumType = BGUtil.GetType(mappedType);
                    if (enumType == null)
                        throw new BGException("Can not deserialize field $: both enum type $ and mapped enum type $ are not found!", field.FullName, typeName,
                            mappedType);
                }
            }

            if (enumType == null) throw new BGException("Can not deserialize field $: enum type $ is not found!", field.FullName, finalType);
            if (!enumType.IsEnum) throw new BGException("Can not deserialize field $: enum type $ is not enum!", field.FullName, finalType);
            if (enumType.GetEnumUnderlyingType() != underlyingType)
                throw new BGException("Can not deserialize field $: enum type $ has wrong underlying type, expected $ found $ !",
                    field.FullName, finalType, underlyingType.FullName, enumType.GetEnumUnderlyingType().FullName);
            return enumType;
        }

        internal static void TryToResolve(BGStorable<T> field, Type newType, Type oldType)
        {
            //try to resolve values with new enum
            var meta = ((BGField)field).Meta;
            for (var i = 0; i < meta.CountEntities; i++)
            {
                var storedValue = field.GetStoredValue(i);
                if (!Enum.IsDefined(newType, storedValue))
                {
                    var enumValue = "[enum name is not resolvable]";
                    try
                    {
                        enumValue = Enum.GetName(oldType, storedValue);
                    }
                    catch
                    {
                        //ignore
                    }

                    throw new BGException(
                        "Can not resolve value with provided enum type $: entity index=$, entity name=$, not resolvable enum value=$(enum index=$)",
                        newType.FullName, i, meta[i].Name, enumValue, storedValue);
                }
            }

        }

        //================================================================================================
        //                                              Utilities
        //================================================================================================
        /// <summary>
        /// Check enum type and underlying type for possible errors
        /// </summary>
        public static string GetErrorForEnumType(Type enumType, Type targetUnderlyingType)
        {
            if (enumType == null) return "enumType can not be null";
            if (!enumType.IsEnum) return BGUtil.Format("enumType $ is not enum", enumType.FullName);

            var underlyingType = Enum.GetUnderlyingType(enumType);
            if (underlyingType != targetUnderlyingType)
                return BGUtil.Format("underlying type mismatch for enum $. Required type is $, but actual type is $",
                    enumType.FullName, targetUnderlyingType.FullName, underlyingType.FullName);

            return null;
        }
    }

    /// <summary>
    /// interface for enum field 
    /// </summary>
    public interface BGFieldEnumI
    {
        /// <summary>
        /// underlying enum type
        /// </summary>
        Type UnderlyingType { get; }

        /// <summary>
        /// enum type
        /// </summary>
        Type EnumType { get; set; }
    }
}