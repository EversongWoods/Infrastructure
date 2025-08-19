// Origine.ResourceSystem/Platform/PlatformResourceLoader.cs


using Cysharp.Threading.Tasks;

using Origine.ResourceSystem.Config;

using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Origine.ResourceSystem.Platform
{
    public abstract class ResourceLoader : IResourceLoader
    {
        protected readonly ResourceConfig Config;

        protected ResourceLoader(ResourceConfig config)
        {
            Config = config;
        }

        public abstract UniTask<ResourceResult<T>> LoadAssetAsync<T>(
            string address,
            IProgress<float> progress = null) where T : UnityEngine.Object;

        public abstract UniTask<ResourceResult<List<T>>> LoadAssetsAsync<T>(
            IList<string> addresses,
            IProgress<float> progress = null) where T : UnityEngine.Object;

        public virtual void ReleaseAsset<T>(T asset) where T : UnityEngine.Object
        {
            if (asset == null) return;
            Addressables.Release(asset);
        }

        public virtual void ReleaseAsset(AsyncOperationHandle handle)
        {
            if (!handle.IsValid()) return;
            Addressables.Release(handle);
        }

        protected virtual void LogError(string message)
        {
            Debug.LogError($"[{GetType().Name}] {message}");
        }

        public static IResourceLoader Create(ResourceConfig config)
        {
#if UNITY_WEBGL
            return new WebGLResourceLoader(config);
#else
            return new MobileResourceLoader(config);
#endif
        }
    }
}
