using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldManyRelationsMultipleContract : BGFieldContract<List<BGEntity>, List<BGRowRef>>, BGBinaryBulkLoaderClass, BGFieldRelationMultipleI, BGManyTablesRelationI
    {
        
    }
}