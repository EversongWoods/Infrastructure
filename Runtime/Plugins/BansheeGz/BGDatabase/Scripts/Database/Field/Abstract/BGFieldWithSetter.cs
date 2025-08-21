namespace Origine.BGDatabase
{
    /// <summary>
    /// slightly optimized call for Codegen (optimization does not use it)
    /// </summary>
    public interface BGFieldWithSetter<T>
    {
        void SetValue(BGEntity entity, T value);
    }
}