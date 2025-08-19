namespace Origine
{
    public interface IInstanceProvider
    {
        object SpawnInstance(IObjectResolver resolver);
    }
}
