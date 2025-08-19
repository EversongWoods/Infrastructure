// Origine.ResourceSystem/Platform/PlatformResourceLoader.cs


using Cysharp.Threading.Tasks;

using Origine.ResourceSystem.Config;

using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Origine.ResourceSystem.Platform
{
    public class MobileResourceLoader : ResourceLoader
    {
        private readonly Dictionary<string, AsyncOperationHandle> _loadingOperations
            = new Dictionary<string, AsyncOperationHandle>();

        public MobileResourceLoader(ResourceConfig config) : base(config)
        {
        }

        public override async UniTask<ResourceResult<T>> LoadAssetAsync<T>(
            string address,
            IProgress<float> progress = null)
        {
            try
            {
                // 检查缓存
                if (_loadingOperations.TryGetValue(address, out var existingHandle))
                    return await WaitForOperation<T>(existingHandle, progress);

                var operation = Addressables.LoadAssetAsync<T>(address);
                _loadingOperations[address] = operation;
                Debug.Log($"Load {typeof(T).Name} asset from address: {address}");

                try
                {
                    //await operation.ToUniTask(progress: progress);
                    await operation.ToUniTask();

                    if (operation.Status == AsyncOperationStatus.Succeeded)
                        return ResourceResult<T>.CreateSuccess(operation.Result);
                    else
                        return ResourceResult<T>.CreateError(operation.OperationException);
                }
                finally
                {
                    _loadingOperations.Remove(address);
                }
            }
            catch (Exception e)
            {
                LogError($"Failed to load asset {address}: {e}");
                return ResourceResult<T>.CreateError(e);
            }
        }

        public override async UniTask<ResourceResult<List<T>>> LoadAssetsAsync<T>(
            IList<string> addresses,
            IProgress<float> progress = null)
        {
            try
            {
                var operations = new List<AsyncOperationHandle<T>>();
                foreach (var address in addresses)
                {
                    var operation = Addressables.LoadAssetAsync<T>(address);
                    operations.Add(operation);
                    _loadingOperations[address] = operation;
                }

                var results = new List<T>();
                float totalProgress = 0f;

                try
                {
                    while (operations.Any(op => !op.IsDone))
                    {
                        totalProgress = operations.Sum(op => op.PercentComplete) / operations.Count;
                        progress?.Report(totalProgress);
                        await UniTask.Yield();
                    }

                    foreach (var operation in operations)
                    {
                        if (operation.Status == AsyncOperationStatus.Succeeded)
                            results.Add(operation.Result);
                        else
                            return ResourceResult<List<T>>.CreateError(operation.OperationException);
                    }

                    return ResourceResult<List<T>>.CreateSuccess(results);
                }
                finally
                {
                    foreach (var address in addresses)
                    {
                        _loadingOperations.Remove(address);
                    }
                }
            }
            catch (Exception e)
            {
                LogError($"Failed to load multiple assets: {e}");
                return ResourceResult<List<T>>.CreateError(e);
            }
        }

        private async UniTask<ResourceResult<T>> WaitForOperation<T>(
            AsyncOperationHandle operation,
            IProgress<float> progress) where T : UnityEngine.Object
        {
            try
            {
                //await operation.ToUniTask(progress: progress);
                await operation.ToUniTask();

                if (operation.Status == AsyncOperationStatus.Succeeded)
                    return ResourceResult<T>.CreateSuccess(operation.Result as T);
                else
                    return ResourceResult<T>.CreateError(operation.OperationException);
            }
            catch (Exception e)
            {
                return ResourceResult<T>.CreateError(e);
            }
        }
    }
}