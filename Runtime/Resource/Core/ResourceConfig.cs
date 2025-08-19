using UnityEngine;

namespace Origine.ResourceSystem.Config
{
    [CreateAssetMenu(fileName = "ResourceConfig", menuName = "Configs/ResourceConfig")]
    public class ResourceConfig : ScriptableObject
    {
        [Header("MinIO Configuration")]
        public string Endpoint;
        public string AccessKey;
        public string SecretKey;
        public string BucketName;
        public bool UseSSL;

        [Header("Cache Settings")]
        public long MaxCacheSize = 1024L * 1024L * 1024L; // 1GB
        public int MaxConcurrentDownloads = 3;
        public int ChunkSize = 1024 * 1024; // 1MB
        public float DownloadTimeout = 30f;

        [Header("Version Control")]
        public string VersionFileName = "version.json";
        public string CatalogFileName = "catalog.json";
        public int MaxStoredVersions = 3;

        [Header("WebGL Specific")]
        public int WebGLMaxConcurrentRequests = 1;
        public float WebGLLoadTimeout = 120f;
        public bool WebGLUseCDN;
        public string WebGLCDNUrl;

        private static ResourceConfig _instance;
        public static ResourceConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Resources.Load<ResourceConfig>("ResourceConfig");
                }
                return _instance;
            }
        }
    }
}
