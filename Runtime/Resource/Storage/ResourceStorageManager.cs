using Cysharp.Threading.Tasks;

using Origine.ResourceSystem.Config;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;

namespace Origine.ResourceSystem.Storage
{
    public class ResourceStorageManager
    {
        private readonly IStorageProvider _primaryStorage;
        private readonly IStorageProvider _localCache;
        private readonly ResourceConfig _config;
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _fileLocks;

        public ResourceStorageManager(ResourceConfig config)
        {
            _config = config;
            _localCache = new LocalStorageProvider(config);
            _primaryStorage = new MinioStorageProvider(config, _localCache);
            _fileLocks = new ConcurrentDictionary<string, SemaphoreSlim>();
        }

        public async UniTask<ResourceResult<byte[]>> ReadFileAsync(
            string path,
            bool useCache = true)
        {
            var lockObj = GetOrCreateLock(path);
            await lockObj.WaitAsync();

            try
            {
                // 如果允许使用缓存，先尝试从本地读取
                if (useCache)
                {
                    var cacheResult = await _localCache.ReadFileAsync(path);
                    if (cacheResult.Success)
                    {
                        return cacheResult;
                    }
                }

                // 从主存储读取
                var result = await _primaryStorage.ReadFileAsync(path);
                if (result.Success && useCache)
                {
                    // 写入缓存
                    await _localCache.WriteFileAsync(path, result.Data);
                }

                return result;
            }
            finally
            {
                lockObj.Release();
            }
        }

        public async UniTask<ResourceResult<List<byte[]>>> ReadFilesAsync(
            IList<string> paths,
            bool useCache = true,
            IProgress<float> progress = null)
        {
            try
            {
                var results = new List<byte[]>();
                float totalProgress = 0f;
                int completedCount = 0;

                foreach (var path in paths)
                {
                    var result = await ReadFileAsync(path, useCache);
                    if (!result.Success)
                    {
                        return ResourceResult<List<byte[]>>.CreateError(result.Error);
                    }

                    results.Add(result.Data);
                    completedCount++;
                    totalProgress = (float)completedCount / paths.Count;
                    progress?.Report(totalProgress);
                }

                return ResourceResult<List<byte[]>>.CreateSuccess(results);
            }
            catch (Exception e)
            {
                return ResourceResult<List<byte[]>>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<bool>> WriteFileAsync(
            string path,
            byte[] data,
            bool updateCache = true)
        {
            var lockObj = GetOrCreateLock(path);
            await lockObj.WaitAsync();

            try
            {
                // 写入主存储
                var result = await _primaryStorage.WriteFileAsync(path, data);
                if (!result.Success)
                {
                    return result;
                }

                // 更新本地缓存
                if (updateCache)
                {
                    await _localCache.WriteFileAsync(path, data);
                }

                return ResourceResult<bool>.CreateSuccess(true);
            }
            finally
            {
                lockObj.Release();
            }
        }

        public async UniTask<ResourceResult<bool>> DeleteFileAsync(string path)
        {
            var lockObj = GetOrCreateLock(path);
            await lockObj.WaitAsync();

            try
            {
                // 从主存储删除
                var result = await _primaryStorage.DeleteFileAsync(path);
                if (result.Success)
                {
                    // 从缓存删除
                    await _localCache.DeleteFileAsync(path);
                }
                return result;
            }
            finally
            {
                lockObj.Release();
                RemoveLock(path);
            }
        }

        public async UniTask<ResourceResult<bool>> ClearCacheAsync()
        {
            return await _localCache.ClearCacheAsync();
        }

        public async UniTask<bool> FileExistsAsync(
            string path,
            bool checkCache = true)
        {
            if (checkCache && await _localCache.FileExistsAsync(path))
                return true;

            return await _primaryStorage.FileExistsAsync(path);
        }

        public async UniTask<ResourceResult<bool>> ValidateCacheAsync(
            IProgress<float> progress = null)
        {
            try
            {
                var cacheFiles = await _localCache.GetAllFilesAsync();
                int processedCount = 0;

                foreach (var file in cacheFiles)
                {
                    var cacheResult = await _localCache.ReadFileAsync(file);
                    var primaryResult = await _primaryStorage.ReadFileAsync(file);

                    if (cacheResult.Success && primaryResult.Success)
                    {
                        var cacheHash = CalculateHash(cacheResult.Data);
                        var primaryHash = CalculateHash(primaryResult.Data);

                        if (cacheHash != primaryHash)
                        {
                            await _localCache.DeleteFileAsync(file);
                        }
                    }
                    else if (cacheResult.Success)
                    {
                        // 主存储中不存在该文件，从缓存中删除
                        await _localCache.DeleteFileAsync(file);
                    }

                    processedCount++;
                    progress?.Report((float)processedCount / cacheFiles.Count());
                }

                return ResourceResult<bool>.CreateSuccess(true);
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        private SemaphoreSlim GetOrCreateLock(string path)
        {
            return _fileLocks.GetOrAdd(path, _ => new SemaphoreSlim(1, 1));
        }

        private void RemoveLock(string path)
        {
            if (_fileLocks.TryRemove(path, out var lockObj))
            {
                lockObj.Dispose();
            }
        }

        private string CalculateHash(byte[] data)
        {
            using var sha256 = SHA256.Create();
            return BitConverter.ToString(sha256.ComputeHash(data))
                .Replace("-", "")
                .ToLower();
        }

        public void Dispose()
        {
            foreach (var lockObj in _fileLocks.Values)
            {
                lockObj.Dispose();
            }
            _fileLocks.Clear();
        }
    }

    public class CacheMetadata
    {
        public string Path { get; set; }
        public string Hash { get; set; }
        public long Size { get; set; }
        public DateTime LastAccess { get; set; }
        public int RefCount { get; set; }
    }

    public class CacheStats
    {
        public long TotalSize { get; set; }
        public long UsedSize { get; set; }
        public int FileCount { get; set; }
        public DateTime LastValidation { get; set; }
    }
}
