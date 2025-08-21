namespace Origine.BGDatabase
{
    public interface BGMetaEntityEB<T> where T:BGEntity
    {
        T GetEntityTyped(int index);
    }
}