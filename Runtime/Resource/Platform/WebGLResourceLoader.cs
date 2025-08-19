// Origine.ResourceSystem/Platform/PlatformResourceLoader.cs


using Cysharp.Threading.Tasks;

using Origine.ResourceSystem.Config;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Origine.ResourceSystem.Platform
{
    public class WebGLResourceLoader : ResourceLoader
    {
        private readonly Dictionary<string, AsyncOperationHandle> _loadingOperations
            = new Dictionary<string, AsyncOperationHandle>();
        private readonly Queue<(string address, TaskCompletionSource<ResourceResult<UnityEngine.Object>> tcs)> _loadQueue
            = new Queue<(string, TaskCompletionSource<ResourceResult<UnityEngine.Object>>)>();
        private int _activeLoads = 0;

        public WebGLResourceLoader(ResourceConfig config) : base(config)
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
                {
                    var result = await WaitForOperation<T>(existingHandle, progress);
                    return result;
                }

                // 如果当前加载数量达到限制，加入队列
                if (_activeLoads >= Config.WebGLMaxConcurrentRequests)
                {
                    var result = await EnqueueLoad<T>(address);
                    return result;
                }

                // 开始新的加载
                return await LoadAssetDirectly<T>(address, progress);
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
                var results = new List<T>();
                var tasks = new List<UniTask<ResourceResult<T>>>();

                foreach (var address in addresses)
                    tasks.Add(LoadAssetAsync<T>(address));

                var loadResults = await UniTask.WhenAll(tasks);

                foreach (var result in loadResults)
                {
                    if (!result.Success)
                        return ResourceResult<List<T>>.CreateError(result.Error);
                    results.Add(result.Data);
                }

                return ResourceResult<List<T>>.CreateSuccess(results);
            }
            catch (Exception e)
            {
                LogError($"Failed to load multiple assets: {e}");
                return ResourceResult<List<T>>.CreateError(e);
            }
        }

        private async UniTask<ResourceResult<T>> LoadAssetDirectly<T>(
            string address,
            IProgress<float> progress) where T : UnityEngine.Object
        {
            _activeLoads++;
            try
            {
                var operation = Addressables.LoadAssetAsync<T>(address);
                _loadingOperations[address] = operation;

                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(Config.WebGLLoadTimeout));

                while (!operation.IsDone)
                {
                    if (cts.Token.IsCancellationRequested)
                    {
                        _loadingOperations.Remove(address);
                        return ResourceResult<T>.CreateError("Load timeout");
                    }

                    progress?.Report(operation.PercentComplete);
                    await UniTask.Yield();
                }

                if (operation.Status == AsyncOperationStatus.Succeeded)
                    return ResourceResult<T>.CreateSuccess(operation.Result);
                else
                    return ResourceResult<T>.CreateError(operation.OperationException);
            }
            finally
            {
                _activeLoads--;
                _loadingOperations.Remove(address);
                TryProcessQueue();
            }
        }

        private async UniTask<ResourceResult<T>> WaitForOperation<T>(
            AsyncOperationHandle operation,
            IProgress<float> progress) where T : UnityEngine.Object
        {
            try
            {
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(Config.WebGLLoadTimeout));

                while (!operation.IsDone)
                {
                    if (cts.Token.IsCancellationRequested)
                        return ResourceResult<T>.CreateError("Load timeout");

                    progress?.Report(operation.PercentComplete);
                    await UniTask.Yield();
                }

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

        private async UniTask<ResourceResult<T>> EnqueueLoad<T>(string address)
            where T : UnityEngine.Object
        {
            var tcs = new TaskCompletionSource<ResourceResult<UnityEngine.Object>>();
            _loadQueue.Enqueue((address, tcs));

            var result = await tcs.Task;
            if (result.Success)
                return ResourceResult<T>.CreateSuccess(result.Data as T);
            return ResourceResult<T>.CreateError(result.Error);
        }

        private void TryProcessQueue()
        {
            while (_activeLoads < Config.WebGLMaxConcurrentRequests &&
                   _loadQueue.Count > 0)
            {
                var (address, tcs) = _loadQueue.Dequeue();
                _ = ProcessQueueItem(address, tcs);
            }
        }

        private async UniTask ProcessQueueItem(
            string address,
            TaskCompletionSource<ResourceResult<UnityEngine.Object>> tcs)
        {
            try
            {
                var result = await LoadAssetDirectly<UnityEngine.Object>(address, null);
                if (result.Success)
                    tcs.SetResult(result);
                else
                    tcs.SetException(result.Error);
            }
            catch (Exception e)
            {
                tcs.SetException(e);
            }
        }
    }
}
