namespace Origine.BGDatabase
{
    public interface BGFieldCodeGenCachedValue<T> where T:BGEntity
    {
        void SetDirty(T entity);
    }
}