using Cysharp.Threading.Tasks;

using Origine.ResourceSystem;

using System;
using System.Collections.Generic;

namespace Origine
{
    public interface IResourceSystem
    {
        UniTask<ResourceResult<bool>> InitializeAsync(string configPath, IProgress<float> progress = null);

        UniTask<ResourceResult<bool>> CheckForUpdatesAsync(bool force = false, IProgress<float> progress = null);

        UniTask<ResourceResult<T>> LoadAssetAsync<T>(string address, LoadPriority priority = LoadPriority.Normal, IProgress<float> progress = null) where T : UnityEngine.Object;

        UniTask<ResourceResult<List<T>>> LoadAssetsAsync<T>(IList<string> addresses, LoadPriority priority = LoadPriority.Normal, IProgress<float> progress = null) where T : UnityEngine.Object;

        UniTask<ResourceResult<bool>> PrewarmAsync(string label, IProgress<float> progress = null);

        UniTask<ResourceResult<bool>> ClearCacheAsync();

        void UnloadAsset<T>(T asset) where T : UnityEngine.Object;
    }
}
