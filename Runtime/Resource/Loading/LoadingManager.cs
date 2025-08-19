// Origine.ResourceSystem/Loading/LoadingManager.cs
using Cysharp.Threading.Tasks;

using Origine.ResourceSystem.Config;

using Priority_Queue;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using UnityEngine;

namespace Origine.ResourceSystem.Loading
{
    public class LoadingManager
    {
        private readonly IResourceLoader _resourceLoader;
        private readonly Dictionary<string, LoadingTask> _loadingTasks;
        private readonly Dictionary<string, AssetReference> _loadedAssets;
        private readonly LoadingPriorityQueue _priorityQueue;
        private readonly int _maxConcurrentLoads;

        public LoadingManager(
            IResourceLoader resourceLoader,
            ResourceConfig config)
        {
            _resourceLoader = resourceLoader;
            _loadingTasks = new Dictionary<string, LoadingTask>();
            _loadedAssets = new Dictionary<string, AssetReference>();
            _priorityQueue = new LoadingPriorityQueue();
            _maxConcurrentLoads =
#if UNITY_WEBGL
                    config.WebGLMaxConcurrentRequests;
#else
                    config.MaxConcurrentDownloads;
#endif
        }

        public async UniTask<ResourceResult<T>> LoadAssetAsync<T>(
            string address,
            LoadPriority priority = LoadPriority.Normal,
            IProgress<float> progress = null) where T : UnityEngine.Object
        {
            // 检查是否已加载
            if (_loadedAssets.TryGetValue(address, out var assetRef))
            {
                if (assetRef.Asset is T asset)
                {
                    assetRef.IncrementRefCount();
                    return ResourceResult<T>.CreateSuccess(asset);
                }
            }

            // 检查是否正在加载
            if (_loadingTasks.TryGetValue(address, out var existingTask))
            {
                var result = await existingTask.Task;
                if (result.Success && result.Data is T typedAsset)
                {
                    return ResourceResult<T>.CreateSuccess(typedAsset);
                }
                return ResourceResult<T>.CreateError(
                    result.Error ?? new Exception("Asset type mismatch"));
            }

            // 创建新的加载任务
            var loadingTask = new LoadingTask(address, priority);
            _loadingTasks[address] = loadingTask;
            _priorityQueue.Enqueue(loadingTask);

            // 处理加载队列
            _ = ProcessLoadingQueue();

            var loadResult = await loadingTask.Task;
            if (loadResult.Success)
            {
                if (loadResult.Data is T resultAsset)
                {
                    _loadedAssets[address] = new AssetReference(resultAsset);
                    return ResourceResult<T>.CreateSuccess(resultAsset);
                }
                return ResourceResult<T>.CreateError("Asset type mismatch");
            }
            return ResourceResult<T>.CreateError(loadResult.Error);
        }

        public async UniTask<ResourceResult<List<T>>> LoadAssetsAsync<T>(
            IList<string> addresses,
            LoadPriority priority = LoadPriority.Normal,
            IProgress<float> progress = null) where T : UnityEngine.Object
        {
            try
            {
                var tasks = addresses.Select(address =>
                    LoadAssetAsync<T>(address, priority)).ToList();

                var results = await UniTask.WhenAll(tasks);

                var successResults = new List<T>();
                foreach (var result in results)
                {
                    if (!result.Success)
                    {
                        return ResourceResult<List<T>>.CreateError(result.Error);
                    }
                    successResults.Add(result.Data);
                }

                return ResourceResult<List<T>>.CreateSuccess(successResults);
            }
            catch (Exception e)
            {
                return ResourceResult<List<T>>.CreateError(e);
            }
        }

        public void UnloadAsset(string address)
        {
            if (_loadedAssets.TryGetValue(address, out var assetRef))
            {
                assetRef.DecrementRefCount();
                if (assetRef.RefCount <= 0)
                {
                    _resourceLoader.ReleaseAsset(assetRef.Asset);
                    _loadedAssets.Remove(address);
                }
            }
        }

        public void UnloadAsset<T>(T asset) where T : UnityEngine.Object
        {
            throw new NotImplementedException();
        }

        private async UniTask ProcessLoadingQueue()
        {
            while (_priorityQueue.Count > 0 &&
                   _loadingTasks.Count <= _maxConcurrentLoads)
            {
                var task = _priorityQueue.Dequeue();
                if (!_loadingTasks.ContainsKey(task.Address))
                    continue;

                try
                {
                    var result = await _resourceLoader.LoadAssetAsync<UnityEngine.Object>(
                        task.Address);
                    task.Complete(result);
                }
                catch (Exception e)
                {
                    task.Complete(ResourceResult<UnityEngine.Object>.CreateError(e));
                }
                finally
                {
                    _loadingTasks.Remove(task.Address);
                }
            }
        }

        private class LoadingTask
        {
            public string Address { get; }
            public LoadPriority Priority { get; }
            private readonly TaskCompletionSource<ResourceResult<UnityEngine.Object>> _tcs;

            public UniTask<ResourceResult<UnityEngine.Object>> Task =>
                _tcs.Task.AsUniTask();

            public LoadingTask(string address, LoadPriority priority)
            {
                Address = address;
                Priority = priority;
                _tcs = new TaskCompletionSource<ResourceResult<UnityEngine.Object>>();
            }

            public void Complete(ResourceResult<UnityEngine.Object> result)
            {
                if (result.Success)
                    _tcs.SetResult(result);
                else
                    _tcs.SetException(result.Error);
            }
        }

        private class AssetReference
        {
            public UnityEngine.Object Asset { get; }
            public int RefCount { get; private set; }

            public AssetReference(UnityEngine.Object asset)
            {
                Asset = asset;
                RefCount = 1;
            }

            public void IncrementRefCount() => RefCount++;
            public void DecrementRefCount() => RefCount--;
        }

        private class LoadingPriorityQueue
        {
            private readonly SimplePriorityQueue<LoadingTask, int> _queue =
                new SimplePriorityQueue<LoadingTask, int>();

            public int Count => _queue.Count;

            public void Enqueue(LoadingTask task)
            {
                _queue.Enqueue(task, GetPriority(task.Priority));
            }

            public LoadingTask Dequeue() => _queue.Dequeue();

            private int GetPriority(LoadPriority priority) => priority switch
            {
                LoadPriority.Critical => 0,
                LoadPriority.High => 1,
                LoadPriority.Normal => 2,
                LoadPriority.Low => 3,
                _ => 2
            };
        }
    }
}
