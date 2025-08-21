using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldListFloatContract : BGFieldContract<List<float>>, BGStorageI<List<float>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}