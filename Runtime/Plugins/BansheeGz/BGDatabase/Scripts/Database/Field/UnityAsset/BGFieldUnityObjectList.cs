/*
<copyright file="BGFieldUnityObjectList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
#if !BG_SA
using Object = UnityEngine.Object;
#endif


namespace Origine.BGDatabase
{
    /// <summary>
    /// list of any Unity assets. Value should be casted from UnityEngine.Object to required type
    /// </summary>
    [FieldDescriptor(Name = "unityObjectList", Folder = "Unity Asset", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerUnityObjectList")]
    public class BGFieldUnityObjectList : BGFieldCachedA<List<Object>, List<string>>,
        BGBinaryBulkLoaderClass, BGAssetLoaderA.WithLoaderI, BGAddressablesAssetListI
    {
        protected virtual char[] StringValueSeparator => AA;
        public override bool ReadOnly => true;
        // public override bool CanBeUsedAsKey => false;

        public const ushort CodeType = 109;

        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;

        public override bool StoredValueIsTheSameAsValueType => false;

        //safe-to-use in multi-threaded environment
        //these lists are used during WRITE phase (which can not be multi-threaded) of serialization only!
        private static readonly List<byte> TempList = new List<byte>();

        private string assetTypeName;
        private Type assetType;
        private bool typeLoadTried;

        private bool allowSubclasses;

        protected BGAssetLoaderA assetLoader;

        /// <inheritdoc />
        public BGAssetLoaderA AssetLoader
        {
            get => assetLoader;
            set
            {
                if (value == assetLoader) return;
                assetLoader = value ?? throw new BGException("Loader can not be null");
                events.MetaWasChanged(Meta);
            }
        }

        public Type AssetType
        {
            set
            {
                if (value == assetType) return;
                if (value == null)
                {
                    assetType = null;
                    assetTypeName = null;
                }
                else
                {
                    if (!value.IsSubclassOf(typeof(Object)))
                        throw new BGException("Can not change assetType because submitted value type is not inherited from UnityEngine.Object, value=$",
                            value.FullName);
                    assetType = value;
                    assetTypeName = value.AssemblyQualifiedName;
                }

                events.MetaWasChanged(Meta);
            }
            get
            {
                if (assetType != null || typeLoadTried) return assetType;
                typeLoadTried = true;
                if (string.IsNullOrEmpty(assetTypeName)) return assetType;

                var type = BGUtil.GetType(assetTypeName);
                if (type != null && type.IsSubclassOf(typeof(Object))) assetType = type;

                return assetType;
            }
        }

        /// <summary>
        /// for type constraint: should subclasses be supported? 
        /// </summary>
        public bool AllowSubclasses
        {
            get => allowSubclasses;
            set
            {
                if (allowSubclasses == value) return;
                allowSubclasses = value;
                events.MetaWasChanged(Meta);
            }
        }


        //for new field
        public BGFieldUnityObjectList(BGMetaEntity meta, string name) : base(meta, name)
        {
            assetLoader = new BGAssetLoaderResources();
        }

        //for existing field
        internal BGFieldUnityObjectList(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldUnityObjectList(meta, id, name);

        //================================================================================================
        //                                             BGAddressablesAssetListI
        //================================================================================================
        /// <inheritdoc />
        public List<string> GetAddressablesAddresses(int entityIndex)
        {
            var values = GetStoredValue(entityIndex);
            if (BGUtil.IsEmpty(values)) return null;
            if (AssetType == typeof(Sprite))
            {
                var result = new List<string>(values.Count);
                foreach (var value in values) result.Add(BGFieldUnitySprite.StoredValueToAddressablesAddress(value));
                return result;

            }
            return values;
        }

        //================================================================================================
        //                                              BGFieldUnityAssetI 
        //================================================================================================
        public List<string> GetAssetPaths(int entityIndex) => GetStoredValue(entityIndex);

        public void SetAssetPaths(int entityIndex, List<string> paths) => SetStoredValue(entityIndex, paths);

        //================================================================================================
        //                                              Config
        //================================================================================================
        /// <inheritdoc />
        public override string ConfigToString()
        {
            var config = new JsonConfig
            {
                LoaderType = assetLoader.GetType().FullName,
                LoaderConfig = assetLoader.ConfigToString(),
                AssetTypeName = assetTypeName,
                AllowSubclasses = allowSubclasses
            };
            return JsonUtility.ToJson(config);
        }

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            if (string.IsNullOrEmpty(config)) assetLoader = new BGAssetLoaderResources();
            else
            {
                var jsonConfig = JsonUtility.FromJson<JsonConfig>(config);
                assetLoader = BGUtil.Create<BGAssetLoaderA>(jsonConfig.LoaderType, false);
                assetLoader.ConfigFromString(jsonConfig.LoaderConfig);
                assetTypeName = jsonConfig.AssetTypeName;
                allowSubclasses = jsonConfig.AllowSubclasses;
            }
        }

        [Serializable]
        protected class JsonConfig
        {
            public string LoaderType;
            public string LoaderConfig;
            public string AssetTypeName;
            public bool AllowSubclasses;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var loaderType = assetLoader.GetType().AssemblyQualifiedName;
            var byteConfig = assetLoader.ConfigToBytes();

            var writer = new BGBinaryWriter(4 +
                                            BGBinaryWriter.GetBytesCount(loaderType) +
                                            BGBinaryWriter.GetBytesCount(byteConfig) +
                                            BGBinaryWriter.GetBytesCount(assetTypeName) +
                                            1
            );

            //version
            writer.AddInt(1);
            //loader type
            writer.AddString(loaderType);
            //loader config
            writer.AddByteArray(byteConfig);

            //additional fields
            writer.AddString(assetTypeName);
            writer.AddBool(allowSubclasses);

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
                    assetLoader = BGUtil.Create<BGAssetLoaderA>(reader.ReadString(), false);
                    assetLoader.ConfigFromBytes(reader.ReadByteArray());
                    //additional fields
                    assetTypeName = reader.ReadString();
                    allowSubclasses = reader.ReadBool();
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
        /// <inheritdoc/>
        public override byte[] ToBytes(int entityIndex)
        {
            var list = this.GetStoredValue(entityIndex);

            var count = list?.Count ?? 0;
            if (count == 0) return null;

            TempList.Clear();
            TempList.AddRange(BGFieldInt.ValueToBytes(count));

            //do not convert to foreach
            for (var i = 0; i < list.Count; i++)
            {
                var value = list[i];
                var valueBytes = BGFieldStringA.ValueToBytes(value);
                if (valueBytes == null) TempList.AddRange(BGFieldInt.ValueToBytes(0));
                else
                {
                    TempList.AddRange(BGFieldInt.ValueToBytes(valueBytes.Length));
                    TempList.AddRange(valueBytes);
                }
            }

            var result = TempList.ToArray();
            TempList.Clear();
            return result;
        }

        /// <inheritdoc/>
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            if (segment.Count < 4) ClearValueNoEvent(entityIndex);
            else
            {
                var count = BGFieldInt.ValueFromBytes(new ArraySegment<byte>(segment.Array, segment.Offset, BGFieldInt.SizeOfTheValue));
                if (count == 0) ClearValueNoEvent(entityIndex);
                else
                {
                    var list = this.GetStoredValue(entityIndex) ?? new List<string>();
                    list.Clear();

                    var cursor = BGFieldInt.SizeOfTheValue;
                    for (var i = 0; i < count; i++)
                    {
                        var length = BGFieldInt.ValueFromBytes(new ArraySegment<byte>(segment.Array, segment.Offset + cursor, BGFieldInt.SizeOfTheValue));
                        cursor += BGFieldInt.SizeOfTheValue;
                        if (length == 0) list.Add("");
                        else
                        {
                            list.Add(Encoding.UTF8.GetString(segment.Array, segment.Offset + cursor, length));
                            cursor += length;
                        }
                    }

                    StoreSet(entityIndex, list);
                }
            }
        }

        /// <inheritdoc />
        public void FromBytes(BGBinaryBulkRequestClass request)
        {
            var array = request.Array;
            var requests = request.CellRequests;
            var length = requests.Length;
            var encoding = Encoding.UTF8;
            for (var i = 0; i < length; i++)
            {
                var cellRequest = requests[i];
                var entityIndex = cellRequest.EntityIndex;
                var offset = cellRequest.Offset;
                try
                {
                    var count = (array[offset + 3] << 24) | (array[offset + 2] << 16) | (array[offset + 1] << 8) | array[offset];
                    if (count == 0) StoreItems[entityIndex] = null;
                    else
                    {
                        var list = StoreItems[entityIndex];
                        if (list == null) list = new List<string>(count);
                        else
                        {
                            list.Clear();
                            if (list.Capacity < count) list.Capacity = count;
                        }

                        StoreItems[entityIndex] = list;

                        var cursor = offset + BGFieldInt.SizeOfTheValue;
                        for (var j = 0; j < count; j++)
                        {
                            var valueLength = (array[cursor + 3] << 24) | (array[cursor + 2] << 16) | (array[cursor + 1] << 8) | array[cursor];
                            cursor += BGFieldInt.SizeOfTheValue;
                            if (valueLength == 0) list.Add("");
                            else
                            {
                                list.Add(encoding.GetString(array, cursor, valueLength));
                                cursor += valueLength;
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    request.OnError?.Invoke(e);
                }
            }
        }

        /// <inheritdoc/>
        public override string ToString(int entityIndex)
        {
            var list = this.GetStoredValue(entityIndex);
            if (BGUtil.IsEmpty(list)) return null;

            var result = "";
            var separator = StringValueSeparator[0];
            for (var i = 0; i < list.Count; i++)
            {
                var value = list[i];
                if (string.IsNullOrEmpty(value)) continue;
                if (result.Length > 0) result += separator;
                result += value.Replace(@"\", @"\\").Replace("" + separator, @"\" + separator);
            }

            return result;
        }

        /// <inheritdoc/>
        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value)) ClearValueNoEvent(entityIndex);
            else
            {
                var separator = StringValueSeparator[0];
                var list = GetStoredValue(entityIndex) ?? new List<string>();
                list.Clear();

                BGFieldListString.Split(list, value, separator, '\\');
                StoreSet(entityIndex, list);
            }
        }


        //================================================================================================
        //                                              Value
        //================================================================================================
        public override List<Object> this[int entityIndex]
        {
            get
            {
                var paths = GetStoredValue(entityIndex);
                if (paths == null || paths.Count == 0) return null;

                var isSprite = AssetType == typeof(Sprite);
                var cacheEnabled = BGAssetsCache.Enabled;
                var result = new List<Object>();
                // var listLoader = assetLoader as BGAssetLoaderA.ListLoader;
                // var toLoad = listLoader == null ? null : new List<string>();
                foreach (var path in paths)
                {
                    if (cacheEnabled && BGAssetsCache.TryToGet(path, out var asset) /*&& Comply(asset)*/) result.Add(asset);
                    else
                    {
                        // if (listLoader != null) toLoad.Add(path);
                        // else
                        // {
                            if (isSprite)
                            {
                                // asset = assetLoader.Load<Sprite>(path);
                                asset = BGFieldUnitySprite.Load(assetLoader, path, () => BGFieldUnitySprite.StoredValueToAddressablesAddress(path));
                            }
                            else asset = assetLoader.Load<Object>(path);

                            if (asset != null /*&& Comply(asset)*/)
                            {
                                result.Add(asset);
                                // if(BGAddressablesMonitor.Enabled) BGAddressablesMonitor.AssetWasLoaded(this, Meta.FindEntityId(entityIndex));
                                if (cacheEnabled) BGAssetsCache.Add(path, asset);
                            }
                        // }
                    }
                }

                /*
                if (toLoad != null && toLoad.Count > 0)
                {
                    if (isSprite)
                    {
                        var loadList = listLoader.LoadList<Sprite>(toLoad);
                        if (loadList.Count > 0)
                        {
                            result.AddRange(loadList);
                        }
                    }
                    else
                    {
                        var loadList = listLoader.LoadList<Object>(toLoad);
                        if(loadList.Count > 0) result.AddRange(loadList);
                    }
                }
                */

                return result;
            }
            set { }
        }

        //too expensive
        public bool Comply(Object asset)
        {
            if (asset == null) return false;
            var type = AssetType;
            if (type == null) return true;
            if (asset.GetType() == type) return true;
            if (allowSubclasses) return asset.GetType().IsSubclassOf(type);
            return false;
        }

        /// <summary>
        /// How much array elements the entity with provided index have
        /// </summary>
        public int CountValues(int entityIndex) => this.GetStoredValue(entityIndex)?.Count ?? 0;

        /// <inheritdoc />
        public override void CopyValue(BGCopyCellRequest request)
        {
            request.CopyStored(this, () =>
            {
                var otherValue = ((BGFieldUnityObjectList)request.FromField).GetStoredValue(request.FromEntityIndex);
                if (otherValue == null || otherValue.Count == 0) ClearValueNoEvent(request.ToEntityIndex);
                else StoreSet(request.ToEntityIndex, new List<string>(otherValue));
            });
        }

        /// <inheritdoc/>
        public override bool AreStoredValuesEqual(BGField field, int myEntityIndex, int otherEntityIndex)
        {
            if (!(field is BGFieldUnityObjectList typed)) return false;

            var valueList = GetStoredValue(myEntityIndex);
            var valueList2 = typed.GetStoredValue(otherEntityIndex);

            var isEmpty = BGUtil.IsEmpty(valueList);
            var isEmpty2 = BGUtil.IsEmpty(valueList2);

            if (isEmpty && isEmpty2) return true;
            if (isEmpty || isEmpty2) return false;

            if (valueList.Count != valueList2.Count) return false;

            for (var i = 0; i < valueList.Count; i++)
            {
                var myValue = valueList[i];
                var myValue2 = valueList2[i];
                if (myValue != myValue2) return false;
            }

            return true;
        }

        /// <summary>
        /// makes sure field has value for entity with id entityId
        /// </summary>
        public List<string> EnsureValue(int entityIndex)
        {
            var list = GetStoredValue(entityIndex);
            if (list != null) return list;

            list = new List<string>();
            StoreSet(entityIndex, list);
            return list;
        }
    }
}