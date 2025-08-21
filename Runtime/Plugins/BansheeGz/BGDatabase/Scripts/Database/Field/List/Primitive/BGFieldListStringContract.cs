using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldListStringContract : BGFieldContract<List<string>>, BGStorageI<List<string>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}