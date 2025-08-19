using Origine.LiteDB;

using UnityEngine;

namespace Origine
{
    /// <summary>
    /// 进度定义
    /// </summary>
    public struct IntCounter : ICounter<int>
    {
        public IntCounter(int curr, int max)
        {
            Current = curr;
            Max = max;
        }

        public int Current { get; set; }
        public int Max { get; set; }

        [BsonIgnore]
        public float Percent => Current / (float)Max;

        public void Add(ICounter<int> counter)
        {
            Current += counter.Current;
            Current = Mathf.Min(Current, Max);
        }

        public bool IsCompleted => Percent >= 1f;

        public new string ToString() => $"{Current}/{Max}";

        public static IntCounter operator +(IntCounter a, IntCounter b) => new IntCounter(a.Current + b.Current, Mathf.Max(a.Max, b.Max));
        public static implicit operator int(IntCounter value) => value.Current;
    }
}
