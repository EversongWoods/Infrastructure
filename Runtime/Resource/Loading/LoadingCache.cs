// Origine.ResourceSystem/Loading/LoadingManager.cs
using Origine.ResourceSystem.Config;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Origine.ResourceSystem.Loading
{
    public class LoadingCache
    {
        private readonly Dictionary<string, CacheEntry> _cache = new();
        private readonly long _maxCacheSize;
        private readonly IStorageProvider _storageProvider;
        private long _currentCacheSize;

        private class CacheEntry
        {
            public WeakReference<UnityEngine.Object> Asset;
            public string Hash;
            public long Size;
            public DateTime LastAccess;
        }

        public LoadingCache(ResourceConfig config, IStorageProvider storageProvider)
        {
            _maxCacheSize = config.MaxCacheSize;
            _storageProvider = storageProvider;
        }

        public bool TryGetCachedAsset<T>(
            string address,
            string hash,
            out T asset) where T : UnityEngine.Object
        {
            asset = null;
            if (_cache.TryGetValue(address, out var entry) && entry.Hash == hash)
            {
                if (entry.Asset.TryGetTarget(out var cachedAsset) && cachedAsset is T typedAsset)
                {
                    entry.LastAccess = DateTime.UtcNow;
                    asset = typedAsset;
                    return true;
                }
                else
                {
                    _cache.Remove(address);
                }
            }
            return false;
        }

        public void CacheAsset<T>(
            string address,
            string hash,
            T asset,
            long size) where T : UnityEngine.Object
        {
            if (_currentCacheSize + size > _maxCacheSize)
            {
                CleanupCache(size);
            }

            _cache[address] = new CacheEntry
            {
                Asset = new WeakReference<UnityEngine.Object>(asset),
                Hash = hash,
                Size = size,
                LastAccess = DateTime.UtcNow
            };
            _currentCacheSize += size;
        }

        private void CleanupCache(long requiredSize)
        {
            var entries = _cache.ToList()
                .OrderBy(kvp => kvp.Value.LastAccess)
                .ToList();

            foreach (var entry in entries)
            {
                if (_currentCacheSize + requiredSize <= _maxCacheSize)
                    break;

                _cache.Remove(entry.Key);
                _currentCacheSize -= entry.Value.Size;
            }
        }
    }
}
