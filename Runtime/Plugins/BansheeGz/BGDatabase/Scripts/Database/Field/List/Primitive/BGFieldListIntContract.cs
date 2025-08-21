using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldListIntContract : BGFieldContract<List<int>>, BGStorageI<List<int>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}