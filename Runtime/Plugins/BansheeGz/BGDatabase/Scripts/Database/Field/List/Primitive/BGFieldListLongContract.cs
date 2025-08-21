using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldListLongContract : BGFieldContract<List<long>>, BGStorageI<List<long>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}