using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldListBoolContract : BGFieldContract<List<bool>>, BGStorageI<List<bool>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}