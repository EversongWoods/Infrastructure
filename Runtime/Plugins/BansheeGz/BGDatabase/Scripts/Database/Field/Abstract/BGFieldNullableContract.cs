using System;

namespace Origine.BGDatabase
{
    public interface BGFieldNullableContract<T> : BGFieldContract<T?>, BGStorageI<T?>, BGBinaryBulkLoaderClass  where T:struct
    {
        
    }
}