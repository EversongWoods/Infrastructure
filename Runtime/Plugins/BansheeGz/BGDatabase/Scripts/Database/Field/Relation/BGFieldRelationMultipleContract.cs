using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldRelationMultipleContract : BGFieldContract<List<BGEntity>, List<BGId>>, 
        BGFieldRelationMultipleI, BGRelationI, BGBinaryBulkLoaderClass, BGReverseRelationCacheFieldI
    {
        BGMetaEntity To { get; }
        bool AllowDuplicates { get; set; }
        void ClearValue(int entityIndex);
    }
}