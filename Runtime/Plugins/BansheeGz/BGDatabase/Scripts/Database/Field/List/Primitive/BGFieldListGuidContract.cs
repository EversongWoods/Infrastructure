using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldListGuidContract : BGFieldContract<List<Guid>>, BGStorageI<List<Guid>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}