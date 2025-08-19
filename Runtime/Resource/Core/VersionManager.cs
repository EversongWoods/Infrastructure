// Origine.ResourceSystem/Version/VersionManager.cs
using Cysharp.Threading.Tasks;

using Origine.ResourceSystem.Config;
using Origine.ResourceSystem.Storage;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Origine.ResourceSystem.Version
{
    public class VersionManager : IVersionManager
    {
        private readonly ResourceConfig _config;
        private readonly ResourceStorageManager _storageProvider;
        private readonly IResourceDownloader _downloader;
        private ResourceVersion _currentVersion;
        private readonly string _versionCachePath;

        public VersionManager(
            ResourceConfig config,
            ResourceStorageManager storageProvider,
            IResourceDownloader downloader)
        {
            _config = config;
            _storageProvider = storageProvider;
            _downloader = downloader;
            _versionCachePath = Path.Combine(Application.persistentDataPath,
                "VersionCache",
                "version.json");
            LoadCachedVersion();
        }

        public async UniTask<ResourceResult<ResourceVersion>> GetCurrentVersionAsync()
        {
            if (_currentVersion != null)
            {
                return ResourceResult<ResourceVersion>.CreateSuccess(_currentVersion);
            }

            try
            {
                var versionData = await _storageProvider.ReadFileAsync(_versionCachePath);
                if (!versionData.Success)
                {
                    return ResourceResult<ResourceVersion>.CreateError("No cached version found");
                }

                _currentVersion = JsonUtility.FromJson<ResourceVersion>(
                    Encoding.UTF8.GetString(versionData.Data));
                return ResourceResult<ResourceVersion>.CreateSuccess(_currentVersion);
            }
            catch (Exception e)
            {
                return ResourceResult<ResourceVersion>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<ResourceVersion>> CheckForUpdatesAsync()
        {
            try
            {
                // 构建版本文件URL
                var versionUrl = GetVersionFileUrl();

                // 下载最新版本信息
                var downloadResult = await _downloader.DownloadAsync(versionUrl);
                if (!downloadResult.Success)
                {
                    return ResourceResult<ResourceVersion>.CreateError(downloadResult.Error);
                }

                var newVersion = JsonUtility.FromJson<ResourceVersion>(
                    Encoding.UTF8.GetString(downloadResult.Data));

                // 检查是否需要更新
                if (_currentVersion != null)
                {
                    var comparison = CompareVersions(_currentVersion.Version, newVersion.Version);
                    if (comparison >= 0)
                    {
                        return ResourceResult<ResourceVersion>.CreateSuccess(null); // 无需更新
                    }

                    // 检查版本兼容性
                    if (!IsVersionCompatible(newVersion.MinCompatibleVersion))
                    {
                        return ResourceResult<ResourceVersion>.CreateError(
                            "Current version is not compatible with the new version");
                    }
                }

                return ResourceResult<ResourceVersion>.CreateSuccess(newVersion);
            }
            catch (Exception e)
            {
                return ResourceResult<ResourceVersion>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<bool>> UpdateToVersionAsync(
            ResourceVersion version,
            IProgress<float> progress = null)
        {
            try
            {
                // 计算需要更新的资源
                var updateList = CalculateUpdateList(version);

                // 下载更新文件
                var downloadResults = await DownloadUpdateFilesAsync(
                    updateList,
                    progress);

                if (!downloadResults.Success)
                {
                    return ResourceResult<bool>.CreateError(downloadResults.Error);
                }

                // 应用更新
                await ApplyUpdatesAsync(version, updateList, downloadResults.Data);

                // 更新当前版本信息
                _currentVersion = version;
                await SaveVersionInfo(version);

                return ResourceResult<bool>.CreateSuccess(true);
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        private void LoadCachedVersion()
        {
            if (!File.Exists(_versionCachePath))
                return;

            try
            {
                var json = File.ReadAllText(_versionCachePath);
                _currentVersion = JsonUtility.FromJson<ResourceVersion>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load cached version: {e}");
            }
        }

        private async UniTask SaveVersionInfo(ResourceVersion version)
        {
            var json = JsonUtility.ToJson(version);
            await _storageProvider.WriteFileAsync(
                _versionCachePath,
                Encoding.UTF8.GetBytes(json));
        }

        private string GetVersionFileUrl()
        {
            var baseUrl = _config.UseSSL ? "https://" : "http://";
            return $"{baseUrl}{_config.Endpoint}/{_config.BucketName}/{_config.VersionFileName}";
        }

        private List<AssetInfo> CalculateUpdateList(ResourceVersion newVersion)
        {
            var updateList = new List<AssetInfo>();

            // 添加或更新的资源
            foreach (var asset in newVersion.Assets)
            {
                var currentAsset = _currentVersion?.Assets
                    .FirstOrDefault(a => a.Address == asset.Address);

                if (currentAsset == null
                    || currentAsset.Hash != asset.Hash)
                    updateList.Add(asset);
            }

            return updateList;
        }

        private async UniTask<ResourceResult<List<byte[]>>> DownloadUpdateFilesAsync(
            List<AssetInfo> updateList,
            IProgress<float> progress)
        {
            var urls = updateList.Select(asset => GetAssetUrl(asset.RemotePath)).ToList();
            var downloadProgress = new Progress<DownloadProgress>(p =>
            {
                progress?.Report(p.Progress);
            });

            return await _downloader.DownloadMultipleAsync(urls, downloadProgress);
        }

        private async UniTask ApplyUpdatesAsync(
            ResourceVersion version,
            List<AssetInfo> updateList,
            List<byte[]> downloadedData)
        {
            // 删除不再需要的资源
            if (version.DeletedAssets != null)
                foreach (var deletedAsset in version.DeletedAssets)
                    await _storageProvider.DeleteFileAsync(deletedAsset);

            // 保存新下载的资源
            for (int i = 0; i < updateList.Count; i++)
            {
                var asset = updateList[i];
                var data = downloadedData[i];
                await _storageProvider.WriteFileAsync(asset.RemotePath, data);
            }

            // 更新Addressables目录
            await UpdateAddressablesCatalog(version);
        }

        private async UniTask UpdateAddressablesCatalog(ResourceVersion version)
        {
            var catalogUrl = GetCatalogUrl(version);
            var operation = Addressables.LoadContentCatalogAsync(catalogUrl);
            await operation.Task;
        }

        private string GetAssetUrl(string assetPath)
        {
            var baseUrl = _config.UseSSL ? "https://" : "http://";
            return $"{baseUrl}{_config.Endpoint}/{_config.BucketName}/{assetPath}";
        }

        private string GetCatalogUrl(ResourceVersion version)
        {
            return GetAssetUrl($"catalogs/{version.Version}/catalog.json");
        }

        private int CompareVersions(string version1, string version2)
        {
            var v1Parts = version1.Split('.').Select(int.Parse).ToArray();
            var v2Parts = version2.Split('.').Select(int.Parse).ToArray();

            for (int i = 0; i < Math.Max(v1Parts.Length, v2Parts.Length); i++)
            {
                var v1 = i < v1Parts.Length ? v1Parts[i] : 0;
                var v2 = i < v2Parts.Length ? v2Parts[i] : 0;

                if (v1 != v2)
                    return v1.CompareTo(v2);
            }

            return 0;
        }

        private bool IsVersionCompatible(string minCompatibleVersion)
        {
            if (string.IsNullOrEmpty(minCompatibleVersion))
                return true;

            return CompareVersions(_currentVersion.Version, minCompatibleVersion) >= 0;
        }
    }

    // Origine.ResourceSystem/Version/UpdateScheduler.cs
    public class UpdateScheduler
    {
        private readonly IVersionManager _versionManager;
        private readonly ResourceConfig _config;
        private bool _isCheckingUpdate;

        public UpdateScheduler(IVersionManager versionManager, ResourceConfig config)
        {
            _versionManager = versionManager;
            _config = config;
        }

        public async UniTask<ResourceResult<bool>> CheckAndUpdateAsync(
            bool force = false,
            IProgress<float> progress = null)
        {
            if (_isCheckingUpdate && !force)
                return ResourceResult<bool>.CreateError("Update check already in progress");

            _isCheckingUpdate = true;

            try
            {
                // 检查更新
                var checkResult = await _versionManager.CheckForUpdatesAsync();
                if (!checkResult.Success)
                    return ResourceResult<bool>.CreateError(checkResult.Error);

                var newVersion = checkResult.Data;
                if (newVersion == null)
                    return ResourceResult<bool>.CreateSuccess(false);

                // 应用更新
                return await _versionManager.UpdateToVersionAsync(newVersion, progress);
            }
            finally
            {
                _isCheckingUpdate = false;
            }
        }

        public async UniTask<ResourceResult<bool>> SchedulePeriodicUpdateChecksAsync(
            TimeSpan interval,
            CancellationToken cancellationToken = default)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    await CheckAndUpdateAsync();
                    await UniTask.Delay(interval, cancellationToken: cancellationToken);
                }
                return ResourceResult<bool>.CreateSuccess(true);
            }
            catch (OperationCanceledException)
            {
                return ResourceResult<bool>.CreateSuccess(false);
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }
    }
}
