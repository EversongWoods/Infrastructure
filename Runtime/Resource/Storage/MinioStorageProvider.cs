// Origine.ResourceSystem/Storage/MinIO/MinioStorageProvider.cs
using Cysharp.Threading.Tasks;

using Origine.ResourceSystem.Config;

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using UnityEngine.Networking;

namespace Origine.ResourceSystem.Storage
{
    public class MinioStorageProvider : IStorageProvider
    {
        private readonly string _endpoint;
        private readonly string _accessKey;
        private readonly string _secretKey;
        private readonly string _bucketName;
        private readonly bool _useSSL;
        private readonly IStorageProvider _localCache;

        public MinioStorageProvider(ResourceConfig config, IStorageProvider localCache)
        {
            _endpoint = config.Endpoint;
            _accessKey = config.AccessKey;
            _secretKey = config.SecretKey;
            _bucketName = config.BucketName;
            _useSSL = config.UseSSL;
            _localCache = localCache;
        }

        public async UniTask<ResourceResult<byte[]>> ReadFileAsync(string path)
        {
            try
            {
                // 先尝试从本地缓存读取
                if (_localCache != null)
                {
                    var cacheResult = await _localCache.ReadFileAsync(path);
                    if (cacheResult.Success)
                    {
                        return cacheResult;
                    }
                }

                // 构建下载URL
                var url = BuildUrl(path);
                using var request = UnityWebRequest.Get(url);

                // 添加认证头
                var authHeader = GenerateAuthHeader("GET", path);
                request.SetRequestHeader("Authorization", authHeader);

                var operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    await UniTask.Yield();
                }

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var data = request.downloadHandler.data;

                    // 缓存到本地
                    if (_localCache != null)
                    {
                        await _localCache.WriteFileAsync(path, data);
                    }

                    return ResourceResult<byte[]>.CreateSuccess(data);
                }
                else
                {
                    return ResourceResult<byte[]>.CreateError(request.error);
                }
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
                var url = BuildUrl(path);
                using var request = new UnityWebRequest(url, "PUT");
                request.uploadHandler = new UploadHandlerRaw(data);
                request.downloadHandler = new DownloadHandlerBuffer();

                // 添加认证头
                var authHeader = GenerateAuthHeader("PUT", path);
                request.SetRequestHeader("Authorization", authHeader);

                var operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    await UniTask.Yield();
                }

                if (request.result == UnityWebRequest.Result.Success)
                {
                    // 同步更新本地缓存
                    if (_localCache != null)
                    {
                        await _localCache.WriteFileAsync(path, data);
                    }
                    return ResourceResult<bool>.CreateSuccess(true);
                }
                else
                {
                    return ResourceResult<bool>.CreateError(request.error);
                }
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
                var url = BuildUrl(path);
                using var request = UnityWebRequest.Delete(url);

                // 添加认证头
                var authHeader = GenerateAuthHeader("DELETE", path);
                request.SetRequestHeader("Authorization", authHeader);

                var operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    await UniTask.Yield();
                }

                if (request.result == UnityWebRequest.Result.Success)
                {
                    // 同步删除本地缓存
                    if (_localCache != null)
                    {
                        await _localCache.DeleteFileAsync(path);
                    }
                    return ResourceResult<bool>.CreateSuccess(true);
                }
                else
                {
                    return ResourceResult<bool>.CreateError(request.error);
                }
            }
            catch (Exception e)
            {
                return ResourceResult<bool>.CreateError(e);
            }
        }

        public async UniTask<ResourceResult<bool>> ClearCacheAsync()
        {
            if (_localCache != null)
            {
                return await _localCache.ClearCacheAsync();
            }
            return ResourceResult<bool>.CreateSuccess(true);
        }

        public async UniTask<bool> FileExistsAsync(string path)
        {
            try
            {
                var url = BuildUrl(path);
                using var request = UnityWebRequest.Head(url);

                // 添加认证头
                var authHeader = GenerateAuthHeader("HEAD", path);
                request.SetRequestHeader("Authorization", authHeader);

                var operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    await UniTask.Yield();
                }

                return request.result == UnityWebRequest.Result.Success;
            }
            catch
            {
                return false;
            }
        }

        public string GetCachePath(string key)
        {
            return _localCache?.GetCachePath(key) ?? key;
        }

        private string BuildUrl(string path)
        {
            var protocol = _useSSL ? "https://" : "http://";
            return $"{protocol}{_endpoint}/{_bucketName}/{path}";
        }

        private string GenerateAuthHeader(string method, string path)
        {
            // MinIO S3 认证实现
            var dateString = DateTime.UtcNow.ToString("yyyyMMddTHHmmssZ");
            var stringToSign = $"{method}\n\n\n{dateString}\n/{_bucketName}/{path}";

            using (var hmac = new HMACSHA1(Encoding.UTF8.GetBytes(_secretKey)))
            {
                var signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(stringToSign)));
                return $"AWS {_accessKey}:{signature}";
            }
        }

        public bool FileExists(string path)
        {
            throw new System.NotImplementedException();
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
