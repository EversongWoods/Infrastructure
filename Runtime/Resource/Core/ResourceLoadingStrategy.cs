using Origine.ResourceSystem.Platform;

using System.Collections.Generic;

namespace Origine.ResourceSystem
{
    public class ResourceLoadingStrategy
    {
        // 基本加载参数
        public int MaxConcurrentLoads { get; set; }            // 最大并发加载数
        public bool PreloadEnabled { get; set; }               // 是否启用预加载
        public bool UseAssetBundle { get; set; }               // 是否使用AssetBundle
        public int ChunkSize { get; set; }                     // 分块大小
        public float Timeout { get; set; }                     // 超时时间

        // 缓存策略
        public bool EnableCache { get; set; } = true;          // 是否启用缓存
        public long MaxCacheSize { get; set; }                 // 最大缓存大小
        public bool AutoCleanCache { get; set; } = true;       // 是否自动清理缓存

        // 加载优先级
        public Dictionary<string, LoadPriority> TypePriorities { get; set; }  // 不同资源类型的优先级
        public Dictionary<string, LoadPriority> LabelPriorities { get; set; } // 不同标签的优先级

        // 重试策略
        public int MaxRetryCount { get; set; } = 3;            // 最大重试次数
        public float RetryInterval { get; set; } = 1f;         // 重试间隔

        // 平台特定参数
        public bool UseWebGLPreloading { get; set; }           // WebGL预加载策略
        public bool UseSwitchCompression { get; set; }         // Switch压缩策略
        public string ConsoleSavePath { get; set; }            // 主机平台存储路径

        public ResourceLoadingStrategy()
        {
            TypePriorities = new Dictionary<string, LoadPriority>();
            LabelPriorities = new Dictionary<string, LoadPriority>();
        }

        // 根据资源类型获取优先级
        public LoadPriority GetPriorityForType(string type)
        {
            return TypePriorities.TryGetValue(type, out var priority)
                ? priority
                : LoadPriority.Normal;
        }

        // 根据标签获取优先级
        public LoadPriority GetPriorityForLabel(string label)
        {
            return LabelPriorities.TryGetValue(label, out var priority)
                ? priority
                : LoadPriority.Normal;
        }

        // 创建平台特定的默认策略
        public static ResourceLoadingStrategy CreateDefault(PlatformType platform)
        {
            var strategy = new ResourceLoadingStrategy();

            switch (platform)
            {
                case PlatformType.WebGL:
                    strategy.MaxConcurrentLoads = 2;
                    strategy.PreloadEnabled = false;
                    strategy.ChunkSize = 512 * 1024;
                    strategy.Timeout = 60f;
                    strategy.UseWebGLPreloading = true;
                    break;

                case PlatformType.Switch:
                    strategy.MaxConcurrentLoads = 4;
                    strategy.PreloadEnabled = true;
                    strategy.ChunkSize = 2 * 1024 * 1024;
                    strategy.Timeout = 30f;
                    strategy.UseSwitchCompression = true;
                    break;

                case PlatformType.PlayStation:
                case PlatformType.Xbox:
                    strategy.MaxConcurrentLoads = 6;
                    strategy.PreloadEnabled = true;
                    strategy.ChunkSize = 4 * 1024 * 1024;
                    strategy.Timeout = 30f;
                    strategy.ConsoleSavePath = PlatformDefines.GetConsoleSavePath();
                    break;

                default:
                    strategy.MaxConcurrentLoads = 8;
                    strategy.PreloadEnabled = true;
                    strategy.ChunkSize = 1024 * 1024;
                    strategy.Timeout = 30f;
                    break;
            }

            // 设置默认的类型优先级
            strategy.TypePriorities = new Dictionary<string, LoadPriority>
            {
                { "Configuration", LoadPriority.Critical },
                { "UI", LoadPriority.High },
                { "Character", LoadPriority.Normal },
                { "Environment", LoadPriority.Low }
            };

            return strategy;
        }
    }
}
