// Origine.ResourceSystem/Platform/PlatformDefines.cs
using System;
using System.Collections.Generic;

using UnityEngine;

#if UNITY_EDITOR
#endif

namespace Origine.ResourceSystem.Platform
{
    public static class PlatformDefines
    {
        public static bool IsWebGL =>
#if UNITY_WEBGL
                true;
#else
                false;
#endif

        public static bool IsConsole =>
#if (UNITY_PS4 || UNITY_PS5 || UNITY_XBOX || UNITY_SWITCH)
                true;
#else
                false;
#endif

        public static bool IsSwitch =>
#if UNITY_SWITCH
                true;
#else
                false;
#endif

        public static bool IsMobile =>
#if (UNITY_IOS || UNITY_ANDROID)
                true;
#else
                false;
#endif

        public static PlatformType CurrentPlatform
        {
            get
            {
#if UNITY_WEBGL
                return PlatformType.WebGL;
#elif UNITY_PS4 || UNITY_PS5
                return PlatformType.PlayStation;
#elif UNITY_XBOX
                return PlatformType.Xbox;
#elif UNITY_SWITCH
                return PlatformType.Switch;
#elif UNITY_IOS
                return PlatformType.iOS;
#elif UNITY_ANDROID
                return PlatformType.Android;
#else
                return PlatformType.PC;
#endif
            }
        }

        internal static string GetConsoleSavePath()
        {
            throw new NotImplementedException();
        }
    }

    public enum PlatformType
    {
        WebGL,
        PlayStation,
        Xbox,
        Switch,
        iOS,
        Android,
        PC
    }

    // 平台特定的配置
    [Serializable]
    public class PlatformConfig
    {
        public int MaxConcurrentDownloads = 6;     // 最大并发下载数
        public int MaxConcurrentLoads = 10;        // 最大并发加载数
        public long MaxCacheSize = 1024L * 1024L * 1024L; // 默认1GB缓存
        public int ChunkSize = 1024 * 1024;        // 分片大小
        public float LoadTimeout = 30f;            // 加载超时时间
        public bool EnablePreload = true;          // 是否启用预加载
        public bool EnableAssetBundle = true;      // 是否启用AssetBundle
        public int PoolSize = 10;                  // 对象池大小
    }

    public class PlatformCompatibility
    {
        private static readonly Dictionary<PlatformType, PlatformConfig> DefaultConfigs = new()
        {
            {
                PlatformType.WebGL,
                new PlatformConfig
                {
                    MaxConcurrentDownloads = 2,    // WebGL限制并发请求
                    MaxConcurrentLoads = 4,
                    MaxCacheSize = 512L * 1024L * 1024L, // 512MB缓存限制
                    ChunkSize = 512 * 1024,        // 较小的分片
                    LoadTimeout = 60f,             // 较长的超时时间
                    EnablePreload = false,         // WebGL不支持后台预加载
                    EnableAssetBundle = true,
                    PoolSize = 5                   // 较小的对象池
                }
            },
            {
                PlatformType.Switch,
                new PlatformConfig
                {
                    MaxConcurrentDownloads = 4,
                    MaxConcurrentLoads = 8,
                    MaxCacheSize = 2048L * 1024L * 1024L, // 2GB缓存
                    ChunkSize = 2 * 1024 * 1024,   // 较大的分片
                    LoadTimeout = 30f,
                    EnablePreload = true,
                    EnableAssetBundle = true,
                    PoolSize = 20
                }
            },
            // 其他平台配置...
        };

        public static PlatformConfig GetPlatformConfig(PlatformType platform)
        {
            if (DefaultConfigs.TryGetValue(platform, out var config))
                return config;

            return new PlatformConfig(); // 默认配置
        }

        public static void ApplyPlatformSpecificSettings()
        {
            var platform = PlatformDefines.CurrentPlatform;
            var config = GetPlatformConfig(platform);

            // WebGL特定设置
            if (platform == PlatformType.WebGL)
            {
                Application.runInBackground = false;
                QualitySettings.asyncUploadTimeSlice = 2;  // 减少每帧异步加载时间
                QualitySettings.asyncUploadBufferSize = 4; // 减少异步加载缓冲区
            }
            // Console特定设置
            else if (platform == PlatformType.PlayStation ||
                     platform == PlatformType.Xbox ||
                     platform == PlatformType.Switch)
            {
                Application.runInBackground = true;
                QualitySettings.asyncUploadTimeSlice = 4;
                QualitySettings.asyncUploadBufferSize = 16;
            }
            // Mobile特定设置
            else if (platform == PlatformType.iOS || platform == PlatformType.Android)
            {
                Application.runInBackground = true;
                QualitySettings.asyncUploadTimeSlice = 3;
                QualitySettings.asyncUploadBufferSize = 8;
            }
        }
    }

#if UNITY_PS4 || UNITY_PS5 || UNITY_XBOX || UNITY_SWITCH
    public class ConsoleStorageProvider : IStorageProvider
    {
        private readonly string _savePath;
        
        public ConsoleStorageProvider()
        {
#if UNITY_PS4 || UNITY_PS5
                _savePath = "/app0/";
#elif UNITY_XBOX
                _savePath = "D:/";
#elif UNITY_SWITCH
                _savePath = "save:/";
#endif
        }

        public async UniTask<ResourceResult<byte[]>> ReadFileAsync(string path)
        {
            try
            {
                string fullPath = Path.Combine(_savePath, path);
                
#if UNITY_SWITCH
                // Switch特定的文件读取实现
                return await ReadSwitchFileAsync(fullPath);
#else
                // 通用Console实现
                return await ReadConsoleFileAsync(fullPath);
#endif
            }
            catch (Exception e)
            {
                return ResourceResult<byte[]>.CreateError(e);
            }
        }

        // 其他接口实现...
    }
#endif
}