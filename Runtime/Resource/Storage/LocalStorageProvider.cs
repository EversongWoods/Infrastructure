// Origine.ResourceSystem/Storage/Local/LocalStorageProvider.cs
using Cysharp.Threading.Tasks;

using Origine.ResourceSystem.Config;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;

namespace Origine.ResourceSystem
{
    public class LocalStorageProvider : IStorageProvider
    {
        private readonly string _cacheRoot;
        private readonly long _maxCacheSize;
        private readonly ConcurrentDictionary<string, CacheEntry> _cacheIndex;
        private long _currentCacheSize;

        private class CacheEntry
        {
            public string Path;
            public long Size;
            public DateTime LastAccess;
            public string Hash;
        }

        public LocalStorageProvider(ResourceConfig config)
        {
            _cacheRoot = Path.Combine(Application.persistentDataPath, "AssetCache");
            _maxCacheSize = config.MaxCacheSize;
            _cacheIndex = new ConcurrentDictionary<string, CacheEntry>();

            Directory.CreateDirectory(_cacheRoot);
            InitializeCacheIndex();
        }

        public async UniTask<ResourceResult<byte[]>> ReadFileAsync(string path)
        {
            try
            {
                var filePath = GetCachePath(path);
                if (!File.Exists(filePath))
                {
                    return ResourceResult<byte[]>.CreateError("File not found in cache");
                }

                var data = await File.ReadAllBytesAsync(filePath);
                UpdateFileAccess(path);
                return ResourceResult<byte[]>.CreateSuccess(data);
            }
            catch (Exception e)
            {
                return ResourceResult<byte[]>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<bool>> WriteFileAsync(string path, byte[] data)
        {
            try
            {
                var filePath = GetCachePath(path);
                var directoryPath = Path.GetDirectoryName(filePath);

                // 确保目录存在
                if (!string.IsNullOrEmpty(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                // 检查并清理缓存空间
                await EnsureCacheSpaceAsync(data.Length);

                // 写入文件
                await File.WriteAllBytesAsync(filePath, data);

                // 更新缓存索引
                var entry = new CacheEntry
                {
                    Path = path,
                    Size = data.Length,
                    LastAccess = DateTime.UtcNow,
                    Hash = CalculateHash(data)
                };

                _cacheIndex[path] = entry;
                _currentCacheSize += data.Length;

                return ResourceResult<bool>.CreateSuccess(true);
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<bool>> DeleteFileAsync(string path)
        {
            try
            {
                var filePath = GetCachePath(path);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);

                    // 更新缓存大小
                    if (_cacheIndex.TryRemove(path, out var entry))
                    {
                        _currentCacheSize -= entry.Size;
                    }
                }
                return ResourceResult<bool>.CreateSuccess(true);
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<bool>> ClearCacheAsync()
        {
            try
            {
                // 清理所有缓存文件
                foreach (var file in Directory.GetFiles(_cacheRoot, "*", SearchOption.AllDirectories))
                {
                    File.Delete(file);
                }

                _cacheIndex.Clear();
                _currentCacheSize = 0;

                return ResourceResult<bool>.CreateSuccess(true);
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        public async UniTask<bool> FileExistsAsync(string path)
        {
            return File.Exists(GetCachePath(path));
        }

        public string GetCachePath(string key)
        {
            // 使用SHA256作为文件名避免路径问题
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(key));
            var hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

            return Path.Combine(_cacheRoot, hashString);
        }

        private void InitializeCacheIndex()
        {
            _currentCacheSize = 0;
            var files = Directory.GetFiles(_cacheRoot, "*", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                var fileInfo = new FileInfo(file);
                var entry = new CacheEntry
                {
                    Path = file.Replace(_cacheRoot, "").TrimStart(Path.DirectorySeparatorChar),
                    Size = fileInfo.Length,
                    LastAccess = fileInfo.LastAccessTime,
                    Hash = CalculateFileHash(file)
                };

                _cacheIndex[entry.Path] = entry;
                _currentCacheSize += entry.Size;
            }
        }

        private async UniTask EnsureCacheSpaceAsync(long requiredSize)
        {
            if (_currentCacheSize + requiredSize <= _maxCacheSize)
                return;

            // 按最后访问时间排序
            var entries = _cacheIndex.OrderBy(kvp => kvp.Value.LastAccess).ToList();

            foreach (var entry in entries)
            {
                if (_currentCacheSize + requiredSize <= _maxCacheSize)
                    break;

                await DeleteFileAsync(entry.Key);
            }
        }

        private void UpdateFileAccess(string path)
        {
            if (_cacheIndex.TryGetValue(path, out var entry))
            {
                entry.LastAccess = DateTime.UtcNow;
            }
        }

        private string CalculateHash(byte[] data)
        {
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(data);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }

        private string CalculateFileHash(string filePath)
        {
            using var sha256 = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            var hashBytes = sha256.ComputeHash(stream);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }

        public bool FileExists(string path)
        {
            throw new NotImplementedException();
        }

        Task<bool> IStorageProvider.FileExistsAsync(string path)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<string>> GetAllFilesAsync()
        {
            throw new NotImplementedException();
        }
    }
}
