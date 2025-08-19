using System;
using System.Collections.Generic;

namespace Origine.ResourceSystem
{
    public class ResourceResult<T>
    {
        public bool Success { get; }
        public T Data { get; }
        public Exception Error { get; }
        public string Message { get; }

        private ResourceResult(bool success,
            T data = default,
            Exception error = null,
            string message = null)
        {
            Success = success;
            Data = data;
            Error = error;
            Message = message;
        }

        public static ResourceResult<T> CreateSuccess(T data) => new(true, data);

        public static ResourceResult<T> CreateError(Exception error) => new(false, error: error);

        public static ResourceResult<T> CreateError(string message) => new(false, message: message);
    }

    public class DownloadProgress
    {
        public long TotalSize { get; set; }
        public long DownloadedSize { get; set; }
        public float Progress => TotalSize > 0 ? (float)DownloadedSize / TotalSize : 0f;
        public string CurrentOperation { get; set; }
        public List<Range> CompletedRanges { get; set; } = new List<Range>();
    }

    [Serializable]
    public class ResourceVersion
    {
        public string Version;
        public string MinCompatibleVersion;
        public DateTime BuildTime;
        public List<AssetInfo> Assets;
        public List<string> DeletedAssets;
        public string[] PrewarmLabels;
    }

    [Serializable]
    public class AssetInfo
    {
        public string Address;       // Addressables地址
        public string RemotePath;    // 远程路径
        public string Hash;          // 文件哈希
        public long Size;            // 文件大小
        public string[] Dependencies; // 依赖项
        public AssetType Type;       // 资源类型
        public CompressionType Compression; // 压缩类型
        public List<string> Tags;    // 标签
    }
}