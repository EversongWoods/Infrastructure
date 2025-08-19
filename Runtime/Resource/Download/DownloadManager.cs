// Origine.ResourceSystem/Download/DownloadManager.cs
using Cysharp.Threading.Tasks;

using Origine.ResourceSystem.Config;
using Origine.ResourceSystem.Storage;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using UnityEngine.Networking;

namespace Origine.ResourceSystem.Download
{
    public class DownloadManager : IResourceDownloader
    {
        private readonly ResourceConfig _config;
        private readonly ResourceStorageManager _storageProvider;
        private readonly Dictionary<string, DownloadTask> _activeTasks;
        private readonly ConcurrentQueue<DownloadRequest> _downloadQueue;
        private readonly SemaphoreSlim _downloadSemaphore;
        private bool _isProcessingQueue;

        public DownloadManager(ResourceConfig config, ResourceStorageManager storageProvider)
        {
            _config = config;
            _storageProvider = storageProvider;
            _activeTasks = new Dictionary<string, DownloadTask>();
            _downloadQueue = new ConcurrentQueue<DownloadRequest>();
            _downloadSemaphore = new SemaphoreSlim(config.MaxConcurrentDownloads);
        }

        public async UniTask<ResourceResult<byte[]>> DownloadAsync(
            string url,
            IProgress<DownloadProgress> progress = null,
            CancellationToken cancellationToken = default)
        {
            // 检查是否已在下载
            if (_activeTasks.TryGetValue(url, out var existingTask))
            {
                return await existingTask.WaitForCompletion(progress);
            }

            // 创建新的下载任务
            var downloadTask = new DownloadTask(url, _config);
            _activeTasks[url] = downloadTask;

            try
            {
                // 等待信号量
                await _downloadSemaphore.WaitAsync(cancellationToken);

                // 开始下载
                var result = await downloadTask.StartDownload(progress, cancellationToken);

                // 如果下载成功且配置了存储，保存到本地
                if (result.Success && _storageProvider != null)
                {
                    var cache = GetCacheKey(url);
                    await _storageProvider.WriteFileAsync(cache, result.Data);
                }

                return result;
            }
            catch (Exception e)
            {
                return ResourceResult<byte[]>.CreateError(e);
            }
            finally
            {
                _downloadSemaphore.Release();
                _activeTasks.Remove(url);
            }
        }

        public async UniTask<ResourceResult<List<byte[]>>> DownloadMultipleAsync(
            IList<string> urls,
            IProgress<DownloadProgress> progress = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var results = new List<byte[]>();
                var tasks = new List<UniTask<ResourceResult<byte[]>>>();
                var totalProgress = new TotalDownloadProgress();

                foreach (var url in urls)
                {
                    var task = DownloadAsync(
                        url,
                        new Progress<DownloadProgress>(p =>
                        {
                            totalProgress.UpdateProgress(url, p);
                            progress?.Report(totalProgress.GetProgress());
                        }),
                        cancellationToken);
                    tasks.Add(task);
                }

                var downloadResults = await UniTask.WhenAll(tasks);

                foreach (var result in downloadResults)
                {
                    if (!result.Success)
                    {
                        return ResourceResult<List<byte[]>>.CreateError(result.Error);
                    }
                    results.Add(result.Data);
                }

                return ResourceResult<List<byte[]>>.CreateSuccess(results);
            }
            catch (Exception e)
            {
                return ResourceResult<List<byte[]>>.CreateError(e);
            }
        }

        private string GetCacheKey(string url) => CalculateHash(Encoding.UTF8.GetBytes(url));

        private string CalculateHash(byte[] data)
        {
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(data);  // 使用 ComputeHash 而不是 HashData
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }

        // 对于文件的哈希计算
        private string CalculateFileHash(string filePath)
        {
            using var sha256 = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            var hashBytes = sha256.ComputeHash(stream);  // 同样使用 ComputeHash
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }
    }

    // Origine.ResourceSystem/Download/DownloadTask.cs
    public class DownloadTask
    {
        private readonly string _url;
        private readonly ResourceConfig _config;
        private readonly List<Range> _completedRanges;
        private TaskCompletionSource<ResourceResult<byte[]>> _completionSource;
        private CancellationTokenSource _timeoutCts;

        public DownloadTask(string url, ResourceConfig config)
        {
            _url = url;
            _config = config;
            _completedRanges = new List<Range>();
            _completionSource = new TaskCompletionSource<ResourceResult<byte[]>>();
        }

        public async UniTask<ResourceResult<byte[]>> StartDownload(
            IProgress<DownloadProgress> progress,
            CancellationToken cancellationToken)
        {
            try
            {
                // 获取文件大小
                var fileSize = await GetFileSizeAsync(_url);
                if (fileSize <= 0)
                {
                    return ResourceResult<byte[]>.CreateError("Invalid file size");
                }

                // 创建下载进度
                var downloadProgress = new DownloadProgress
                {
                    TotalSize = fileSize,
                    CompletedRanges = _completedRanges
                };

                // 创建超时取消令牌
                using (_timeoutCts = new CancellationTokenSource((int)_config.DownloadTimeout))
                using (var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                    cancellationToken, _timeoutCts.Token))
                {
                    // 下载文件块
                    var chunks = await DownloadChunksAsync(
                        fileSize,
                        downloadProgress,
                        progress,
                        linkedCts.Token);

                    // 合并文件块
                    var result = CombineChunks(chunks, fileSize);
                    return ResourceResult<byte[]>.CreateSuccess(result);
                }
            }
            catch (OperationCanceledException)
            {
                return ResourceResult<byte[]>.CreateError("Download timeout or cancelled");
            }
            catch (Exception e)
            {
                return ResourceResult<byte[]>.CreateError(e);
            }
        }

        private async UniTask<long> GetFileSizeAsync(string url)
        {
            using var request = UnityWebRequest.Head(url);
            await request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success &&
                request.GetResponseHeader("Content-Length") != null)
            {
                return long.Parse(request.GetResponseHeader("Content-Length"));
            }
            return -1;
        }

        private async UniTask<Dictionary<long, byte[]>> DownloadChunksAsync(
            long fileSize,
            DownloadProgress progress,
            IProgress<DownloadProgress> userProgress,
            CancellationToken cancellationToken)
        {
            var chunks = new Dictionary<long, byte[]>();
            var ranges = GetIncompleteRanges(fileSize);
            var downloadTasks = new List<UniTask<(long start, byte[] data)>>();

            foreach (var range in ranges)
            {
                downloadTasks.Add(DownloadChunkAsync(range, progress, userProgress, cancellationToken));
            }

            var results = await UniTask.WhenAll(downloadTasks);
            foreach (var (start, data) in results)
            {
                chunks[start] = data;
            }

            return chunks;
        }

        private async UniTask<(long start, byte[] data)> DownloadChunkAsync(
            Range range,
            DownloadProgress progress,
            IProgress<DownloadProgress> userProgress,
            CancellationToken cancellationToken)
        {
            using var request = UnityWebRequest.Get(_url);
            request.SetRequestHeader("Range", $"bytes={range.Start}-{range.End}");

            var operation = request.SendWebRequest();
            while (!operation.isDone)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    request.Abort();
                    throw new OperationCanceledException();
                }

                progress.DownloadedSize = range.Start.Value + (long)request.downloadedBytes;
                userProgress?.Report(progress);
                await UniTask.Yield();
            }

            if (request.result == UnityWebRequest.Result.Success)
            {
                _completedRanges.Add(range);
                return (range.Start.Value, request.downloadHandler.data);
            }

            throw new Exception($"Failed to download chunk: {request.error}");
        }

        private List<Range> GetIncompleteRanges(long fileSize)
        {
            var ranges = new List<Range>();
            var sortedRanges = _completedRanges.OrderBy(r => r.Start).ToList();
            long currentPosition = 0;

            foreach (var completedRange in sortedRanges)
            {
                if (completedRange.Start.Value > currentPosition)
                {
                    ranges.Add(new Range(new Index((int)currentPosition), (int)(completedRange.Start.Value - 1)));
                }
                currentPosition = completedRange.End.Value + 1;
            }

            if (currentPosition < fileSize)
            {
                ranges.Add(new Range(new Index((int)currentPosition), (int)fileSize - 1));
            }

            return ranges;
        }

        private byte[] CombineChunks(Dictionary<long, byte[]> chunks, long totalSize)
        {
            var result = new byte[totalSize];
            foreach (var chunk in chunks.OrderBy(c => c.Key))
            {
                Buffer.BlockCopy(
                    chunk.Value, 0,
                    result, (int)chunk.Key,
                    chunk.Value.Length);
            }
            return result;
        }

        public async UniTask<ResourceResult<byte[]>> WaitForCompletion(
            IProgress<DownloadProgress> progress)
        {
            try
            {
                return await _completionSource.Task.AsUniTask();
            }
            catch (Exception e)
            {
                return ResourceResult<byte[]>.CreateError(e);
            }
        }
    }

    // Origine.ResourceSystem/Download/TotalDownloadProgress.cs
    public class TotalDownloadProgress
    {
        private readonly Dictionary<string, DownloadProgress> _progressMap = new();

        public void UpdateProgress(string url, DownloadProgress progress)
        {
            _progressMap[url] = progress;
        }

        public DownloadProgress GetProgress()
        {
            var totalSize = 0L;
            var downloadedSize = 0L;

            foreach (var progress in _progressMap.Values)
            {
                totalSize += progress.TotalSize;
                downloadedSize += progress.DownloadedSize;
            }

            return new DownloadProgress
            {
                TotalSize = totalSize,
                DownloadedSize = downloadedSize,
                CurrentOperation = $"Downloading {_progressMap.Count} files..."
            };
        }
    }
}
