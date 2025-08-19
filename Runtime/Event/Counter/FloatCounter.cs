using Origine.LiteDB;

using UnityEngine;

namespace Origine
{
    public struct FloatCounter : ICounter<float>
    {
        public FloatCounter(float min, float max)
        {
            Max = max;
            Current = min;
        }

        public float Current { get; set; }
        public float Max { get; set; }

        [BsonIgnore]
        public float Percent => Current / Max;

        public void Add(ICounter<float> counter)
        {
            Current += counter.Current;
            Current = Mathf.Max(Current, Max);
        }

        public new string ToString() => $"{Current}/{Max}";

        public static FloatCounter operator +(FloatCounter a, FloatCounter b) => new FloatCounter(a.Current + b.Current, Mathf.Max(a.Max, b.Max));
        public static implicit operator float(FloatCounter value) => value.Current;
    }

}
