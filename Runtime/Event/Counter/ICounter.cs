using System;

namespace Origine
{
    public interface ICounter
    {
        float Percent { get; }
        public bool IsCompleted => Percent >= 1f;
    }

    public interface ICounter<T> : ICounter where T : struct
    {
        T Max { get; }
        T Current { get; }

        void Add(ICounter<T> counter);

        string ToString() => $"{Current}/{Max}";
        string ToPercentString() => $"{Math.Round(Percent, 2)}/{100}";
    }
}
