using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldListDoubleContract : BGFieldContract<List<double>>, BGStorageI<List<double>>, BGBinaryBulkLoaderClass, BGListI 
    {
        
    }
}