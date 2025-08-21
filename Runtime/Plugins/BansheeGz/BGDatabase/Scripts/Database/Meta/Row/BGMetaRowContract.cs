namespace Origine.BGDatabase
{
    public interface BGMetaRowContract : BGMetaEntityContract
    {
        BGMetaRow Duplicate(string newMetaName, bool copyData);
    }
}