// Origine.ResourceSystem/Core/Interfaces/IResourceLoader
using Cysharp.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using UnityEngine.ResourceManagement.AsyncOperations;

namespace Origine.ResourceSystem
{
    public interface IResourceLoader
    {
        UniTask<ResourceResult<T>> LoadAssetAsync<T>(
            string address,
            IProgress<float> progress = null) where T : UnityEngine.Object;

        UniTask<ResourceResult<List<T>>> LoadAssetsAsync<T>(
            IList<string> addresses,
            IProgress<float> progress = null) where T : UnityEngine.Object;

        void ReleaseAsset<T>(T asset) where T : UnityEngine.Object;
        void ReleaseAsset(AsyncOperationHandle handle);
    }

    public interface IResourceDownloader
    {
        UniTask<ResourceResult<byte[]>> DownloadAsync(
            string url,
            IProgress<DownloadProgress> progress = null,
            CancellationToken cancellationToken = default);

        UniTask<ResourceResult<List<byte[]>>> DownloadMultipleAsync(
            IList<string> urls,
            IProgress<DownloadProgress> progress = null,
            CancellationToken cancellationToken = default);
    }

    public interface IVersionManager
    {
        UniTask<ResourceResult<ResourceVersion>> GetCurrentVersionAsync();
        UniTask<ResourceResult<ResourceVersion>> CheckForUpdatesAsync();
        UniTask<ResourceResult<bool>> UpdateToVersionAsync(ResourceVersion version, IProgress<float> progress = null);
    }

    public interface IStorageProvider
    {
        Task<IEnumerable<string>> GetAllFilesAsync();
        UniTask<ResourceResult<byte[]>> ReadFileAsync(string path);
        UniTask<ResourceResult<bool>> WriteFileAsync(string path, byte[] data);
        UniTask<ResourceResult<bool>> DeleteFileAsync(string path);
        UniTask<ResourceResult<bool>> ClearCacheAsync();
        bool FileExists(string path);
        string GetCachePath(string key);
        Task<bool> FileExistsAsync(string path);
    }
}