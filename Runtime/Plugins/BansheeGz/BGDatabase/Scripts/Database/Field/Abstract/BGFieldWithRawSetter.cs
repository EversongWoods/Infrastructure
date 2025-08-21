namespace Origine.BGDatabase
{
    /// <summary>
    /// highly optimized call for Codegen bypassing events
    /// </summary>
    public interface BGFieldWithRawSetter<T>
    {
        void SetRawValue(BGEntity entity, T value);
    }
}