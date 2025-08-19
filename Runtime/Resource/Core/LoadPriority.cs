namespace Origine.ResourceSystem
{
    public enum AssetType
    {
        Prefab,
        Texture,
        Audio,
        Scene,
        Config,
        Bundle,
        Other
    }

    public enum CompressionType
    {
        None,
        Gzip,
        Brotli,
        LZ4
    }

    public enum LoadPriority
    {
        Low,
        Normal,
        High,
        Critical
    }

    public enum ResourceState
    {
        NotLoaded,
        Loading,
        Loaded,
        Failed,
        Unloading
    }
}
