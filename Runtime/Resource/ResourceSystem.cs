using Cysharp.Threading.Tasks;

using Origine.ResourceSystem.Config;
using Origine.ResourceSystem.Download;
using Origine.ResourceSystem.Loading;
using Origine.ResourceSystem.Platform;
using Origine.ResourceSystem.Storage;
using Origine.ResourceSystem.Version;

using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Origine.ResourceSystem
{
    public class ResourceSystem : GameModule, IResourceSystem
    {
        private ResourceConfig _config;
        private LoadingManager _loadingManager;
        private ResourceStorageManager _storageManager;
        private VersionManager _versionManager;
        private UpdateScheduler _updateScheduler;
        private DownloadManager _downloadManager;
        private LoadingPrewarmer _prewarmer;
        private IResourceLoader _resourceLoader;
        private bool _isInitialized;

        public async UniTask<ResourceResult<bool>> InitializeAsync(string configPath, IProgress<float> progress = null)
        {
            if (_isInitialized)
                return ResourceResult<bool>.CreateSuccess(true);

            _config = await Addressables.LoadAssetAsync<ResourceConfig>($"{configPath}/{nameof(ResourceConfig)}.asset").Task.AsUniTask();
            if (!_config)
                throw new NullReferenceException($"缺少资源配置文件 ResourceConfig, 请在 {configPath} 目录下创建！");

            try
            {
                // 初始化各个模块
                _resourceLoader = ResourceLoader.Create(_config);
                _storageManager = new ResourceStorageManager(_config);
                _downloadManager = new DownloadManager(_config, _storageManager);
                _loadingManager = new LoadingManager(_resourceLoader, _config);
                _versionManager = new VersionManager(_config, _storageManager, _downloadManager);
                _updateScheduler = new UpdateScheduler(_versionManager, _config);
                _prewarmer = new LoadingPrewarmer(_loadingManager);

                // 初始化 Addressables
                var initResult = await InitializeAddressablesAsync(progress);
                if (!initResult.Success)
                    return initResult;

                _isInitialized = true;
                return ResourceResult<bool>.CreateSuccess(true);
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<bool>> CheckForUpdatesAsync(bool force = false, IProgress<float> progress = null)
        {
            if (!_isInitialized)
                return ResourceResult<bool>.CreateError("Resource system not initialized");

            try
            {
                return await _updateScheduler.CheckAndUpdateAsync(force, progress);
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<T>> LoadAssetAsync<T>(string address, LoadPriority priority = LoadPriority.Normal, IProgress<float> progress = null) where T : UnityEngine.Object
        {
            if (!_isInitialized)
                return ResourceResult<T>.CreateError("Resource system not initialized");

            try
            {
                return await _loadingManager.LoadAssetAsync<T>(address, priority, progress);
            }
            catch (Exception e)
            {
                return ResourceResult<T>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<List<T>>> LoadAssetsAsync<T>(IList<string> addresses, LoadPriority priority = LoadPriority.Normal, IProgress<float> progress = null) where T : UnityEngine.Object
        {
            if (!_isInitialized)
                return ResourceResult<List<T>>.CreateError("Resource system not initialized");

            try
            {
                return await _loadingManager.LoadAssetsAsync<T>(addresses, priority, progress);
            }
            catch (Exception e)
            {
                return ResourceResult<List<T>>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<bool>> PrewarmAsync(string label, IProgress<float> progress = null)
        {
            if (!_isInitialized)
                return ResourceResult<bool>.CreateError("Resource system not initialized");

            try
            {
                return await _prewarmer.PrewarmAssetsAsync(label, progress);
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        public void UnloadAsset<T>(T asset) where T : UnityEngine.Object
        {
            if (!_isInitialized)
                return;

            _loadingManager.UnloadAsset(asset);
        }

        public async UniTask<ResourceResult<bool>> ClearCacheAsync()
        {
            if (!_isInitialized)
                return ResourceResult<bool>.CreateError("Resource system not initialized");

            try
            {
                var result = await _storageManager.ClearCacheAsync();
                if (result.Success)
                    await Addressables.CleanBundleCache();
                return result;
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        private async UniTask<ResourceResult<bool>> InitializeAddressablesAsync(IProgress<float> progress)
        {
            try
            {
                var operation = Addressables.InitializeAsync();
                while (!operation.IsDone)
                {
                    progress?.Report(operation.PercentComplete);
                    await UniTask.Yield();
                }

                if (operation.Status == AsyncOperationStatus.Succeeded)
                    return ResourceResult<bool>.CreateSuccess(true);
                else
                    return ResourceResult<bool>.CreateError(operation.OperationException ?? new Exception("Failed to initialize Addressables"));
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        public override void OnDispose()
        {
            base.OnDispose();
            _storageManager?.Dispose();
        }

    }
}
