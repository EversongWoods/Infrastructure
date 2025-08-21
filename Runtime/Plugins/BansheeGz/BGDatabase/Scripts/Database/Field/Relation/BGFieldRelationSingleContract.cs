namespace Origine.BGDatabase
{
    /// <summary>
    /// BGFieldRelationSingleI was reserved for another purpose, can not use it  
    /// </summary>
    public interface BGFieldRelationSingleContract : BGFieldContract<BGEntity, BGId>, BGFieldRelationSingleI, BGRelationI, BGBinaryBulkLoaderClass
    {
        BGMetaEntity To { get; }
    }
}