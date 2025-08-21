namespace Origine.BGDatabase
{
    public interface BGCachedValueProvider<T> where T:BGEntity
    {
        void SetDirty(T entity);
    }
}