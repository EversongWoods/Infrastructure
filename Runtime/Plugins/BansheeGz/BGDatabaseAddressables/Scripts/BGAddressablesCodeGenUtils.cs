/*
<copyright file="BGAddressablesCodeGenUtils.cs" company="Origine">
    Copyright (c) 2018-2020 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase
{
    public static class BGAddressablesCodeGenUtils
    {
        public static AsyncOperationHandle<T>? LoadAsync<T, K>(BGFieldUnityAssetA<K> field, int entityIndex, Action<T> completedCallback)
            where T : Object where K : Object
        {
            string path = null;
            if (BGAssetsCache.Enabled)
            {
                path = field.GetStoredValue(entityIndex);
                if (string.IsNullOrEmpty(path)) return null;
                if (BGAssetsCache.TryToGet(path, out var asset) && asset is T t)
                {
                    completedCallback?.Invoke(t);
                    return null;
                }
            }

            var address = field.GetAddressablesAddress(entityIndex);
            if (string.IsNullOrEmpty(address)) return null;
            var handle = Addressables.LoadAssetAsync<T>(address);
            if (completedCallback != null)
                handle.Completed += op =>
                {
                    if (op.Status != AsyncOperationStatus.Succeeded) return;
                    if (BGAddressablesMonitor.Enabled) BGAddressablesMonitor.AssetWasLoaded(field, field.Meta.FindEntityId(entityIndex));
                    if (BGAssetsCache.Enabled) BGAssetsCache.Add(path, op.Result);
                    completedCallback(op.Result);
                };
            return handle;
        }

        public static AsyncOperationHandle<IList<T>>? LoadAllAsync<T>(BGFieldUnityAssetArrayA<T> field, 
            int entityIndex, Action<IList<T>> completedCallback) where T: Object
        {
            string path = null;
            if (BGAssetsCache.Enabled)
            {
                path = field.GetStoredValue(entityIndex);
                if (string.IsNullOrEmpty(path)) return null;
                if (BGAssetsCache.TryToGetAll(path, out var asset) && asset is T[] a)
                {
                    completedCallback?.Invoke(a);
                    return null;
                }
            }

            var address = field.GetAddressablesAddress(entityIndex);
            if (string.IsNullOrEmpty(address)) return null;
            var handle = Addressables.LoadAssetAsync<IList<T>>(address);
            if (completedCallback != null)
                handle.Completed += op =>
                {
                    if (op.Status != AsyncOperationStatus.Succeeded) return;
                    if (BGAddressablesMonitor.Enabled) BGAddressablesMonitor.AssetWasLoaded(field, field.Meta.FindEntityId(entityIndex));
                    if (BGAssetsCache.Enabled) BGAssetsCache.AddAll(path, (T[])op.Result);
                    completedCallback(op.Result);
                };
            return handle;
        }


        public static AsyncOperationHandle<IList<T>>? LoadListAsync<T>(BGFieldUnityObjectList field, int entityIndex, Action<List<T>> completedCallback)
            where T : Object
        {
            var storeValues = field.GetStoredValue(entityIndex);
            if (BGUtil.IsEmpty(storeValues)) return null;
            var paths = new List<string>(storeValues);
            var addresses = field.GetAddressablesAddresses(entityIndex);
            var result = new List<T>();
            if (BGAssetsCache.Enabled)
            {
                var toRemove = new List<int>();
                for (var i = 0; i < paths.Count; i++)
                {
                    var path = paths[i];
                    if (BGAssetsCache.TryToGet(path, out var asset) && asset is T t)
                    {
                        result.Add(t);
                        toRemove.Add(i);
                    }
                }

                if (toRemove.Count > 0)
                {
                    for (var i = toRemove.Count - 1; i >= 0; i--)
                    {
                        paths.RemoveAt(i);
                        addresses.RemoveAt(i);
                    }
                }
            }


            if (BGUtil.IsEmpty(addresses))
            {
                completedCallback?.Invoke(result);
                return null;
            }

            var handle = Addressables.LoadAssetsAsync<T>(addresses, null, Addressables.MergeMode.Union);
            if (completedCallback != null)
                handle.Completed += op =>
                {
                    if (op.Status != AsyncOperationStatus.Succeeded) return;
                    // if (BGAddressablesMonitor.Enabled) BGAddressablesMonitor.AssetWasLoaded(field, field.Meta.FindEntityId(entityIndex));
                    if (BGAssetsCache.Enabled)
                    {
                        if (paths.Count == op.Result.Count)
                        {
                            for (var i = 0; i < paths.Count; i++) BGAssetsCache.Add(paths[i], op.Result[i]);
                        }
                    }

                    result.AddRange(op.Result);
                    completedCallback(result);
                };
            return handle;
        }
    }
}