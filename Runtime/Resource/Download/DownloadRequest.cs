// Origine.ResourceSystem/Download/Models/DownloadRequest.cs
using Cysharp.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Origine.ResourceSystem.Download
{
    public class DownloadRequest
    {
        public string Url { get; }
        public string SavePath { get; }
        public long Size { get; }
        public string Hash { get; }
        public LoadPriority Priority { get; }
        public bool UseCache { get; }
        public IProgress<float> Progress { get; }
        public CancellationToken CancellationToken { get; }

        public DownloadRequest(
            string url,
            string savePath = null,
            long size = 0,
            string hash = null,
            LoadPriority priority = LoadPriority.Normal,
            bool useCache = true,
            IProgress<float> progress = null,
            CancellationToken cancellationToken = default)
        {
            Url = url;
            SavePath = savePath;
            Size = size;
            Hash = hash;
            Priority = priority;
            UseCache = useCache;
            Progress = progress;
            CancellationToken = cancellationToken;
        }
    }

    // 下载请求的结果
    public class DownloadRequestResult
    {
        public bool Success { get; set; }
        public byte[] Data { get; set; }
        public string Error { get; set; }
        public long DownloadedSize { get; set; }
        public float Duration { get; set; }
        public List<Range> CompletedRanges { get; set; }

        public static DownloadRequestResult CreateSuccess(
            byte[] data,
            long downloadedSize,
            float duration,
            List<Range> completedRanges = null)
        {
            return new DownloadRequestResult
            {
                Success = true,
                Data = data,
                DownloadedSize = downloadedSize,
                Duration = duration,
                CompletedRanges = completedRanges ?? new List<Range>()
            };
        }

        public static DownloadRequestResult CreateError(string error)
        {
            return new DownloadRequestResult
            {
                Success = false,
                Error = error,
                CompletedRanges = new List<Range>()
            };
        }
    }

    // 下载请求的状态
    public enum DownloadRequestState
    {
        Waiting,        // 等待下载
        Downloading,    // 正在下载
        Completed,      // 下载完成
        Failed,         // 下载失败
        Cancelled,      // 已取消
        Paused         // 已暂停
    }

    // 下载请求的优先级规则
    public class DownloadRequestPriorityComparer : IComparer<DownloadRequest>
    {
        public int Compare(DownloadRequest x, DownloadRequest y)
        {
            if (x == null || y == null)
                return 0;

            // 首先按优先级比较
            var priorityComparison = x.Priority.CompareTo(y.Priority);
            if (priorityComparison != 0)
                return priorityComparison;

            // 如果优先级相同，可以添加其他比较规则
            // 例如：文件大小、请求时间等

            return 0;
        }
    }

    // 下载请求跟踪器
    public class DownloadRequestTracker
    {
        public DownloadRequest Request { get; }
        public DownloadRequestState State { get; private set; }
        public DateTime StartTime { get; private set; }
        public long BytesDownloaded { get; private set; }
        public float Progress { get; private set; }
        public List<Range> CompletedRanges { get; private set; }
        public Exception LastError { get; private set; }

        private readonly TaskCompletionSource<DownloadRequestResult> _completionSource;

        public DownloadRequestTracker(DownloadRequest request)
        {
            Request = request;
            State = DownloadRequestState.Waiting;
            CompletedRanges = new List<Range>();
            _completionSource = new TaskCompletionSource<DownloadRequestResult>();
        }

        public UniTask<DownloadRequestResult> Task => _completionSource.Task.AsUniTask();

        public void Start()
        {
            State = DownloadRequestState.Downloading;
            StartTime = DateTime.UtcNow;
        }

        public void UpdateProgress(long bytesDownloaded, float progress)
        {
            BytesDownloaded = bytesDownloaded;
            Progress = progress;
            Request.Progress?.Report(progress);
        }

        public void AddCompletedRange(Range range)
        {
            CompletedRanges.Add(range);
        }

        public void Complete(DownloadRequestResult result)
        {
            State = result.Success ? DownloadRequestState.Completed : DownloadRequestState.Failed;
            if (result.Success)
                _completionSource.SetResult(result);
            else
            {
                LastError = new Exception(result.Error);
                _completionSource.SetException(LastError);
            }
        }

        public void Cancel()
        {
            State = DownloadRequestState.Cancelled;
            _completionSource.SetCanceled();
        }

        public void Pause()
        {
            State = DownloadRequestState.Paused;
        }

        public void Resume()
        {
            State = DownloadRequestState.Downloading;
        }
    }
}
