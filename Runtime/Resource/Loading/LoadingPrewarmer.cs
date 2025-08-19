// Origine.ResourceSystem/Loading/LoadingManager.cs
using Cysharp.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Origine.ResourceSystem.Loading
{
    public class LoadingPrewarmer
    {
        private readonly LoadingManager _loadingManager;
        private readonly Dictionary<string, PrewarmInfo> _prewarmCache = new();

        private class PrewarmInfo
        {
            public UnityEngine.Object[] Assets;
            public int ReferenceCount;
            public DateTime LastAccess;
        }

        public LoadingPrewarmer(LoadingManager loadingManager)
        {
            _loadingManager = loadingManager;
        }

        public async UniTask<ResourceResult<bool>> PrewarmAssetsAsync(string label, IProgress<float> progress = null)
        {
            try
            {
                var operation = Addressables.LoadAssetsAsync<UnityEngine.Object>(label, obj => { /* Just load */ });

                while (!operation.IsDone)
                {
                    progress?.Report(operation.PercentComplete);
                    await UniTask.Yield();
                }

                if (operation.Status == AsyncOperationStatus.Succeeded)
                {
                    _prewarmCache[label] = new PrewarmInfo
                    {
                        Assets = operation.Result.ToArray(),
                        ReferenceCount = 1,
                        LastAccess = DateTime.UtcNow
                    };
                    return ResourceResult<bool>.CreateSuccess(true);
                }
                else
                {
                    return ResourceResult<bool>.CreateError(operation.OperationException);
                }
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        public void ReleasePrewarmedAssets(string label)
        {
            if (!_prewarmCache.TryGetValue(label, out var info))
                return;

            info.ReferenceCount--;
            if (info.ReferenceCount <= 0)
            {
                foreach (var asset in info.Assets)
                    _loadingManager.UnloadAsset(asset.name);
                _prewarmCache.Remove(label);
            }
        }
    }
}
