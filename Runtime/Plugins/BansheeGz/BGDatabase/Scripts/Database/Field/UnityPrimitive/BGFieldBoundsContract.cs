using UnityEngine;

namespace Origine.BGDatabase
{
    public interface BGFieldBoundsContract : BGFieldContract<Bounds>, BGStorageI<Bounds>, BGBinaryBulkLoaderStruct, BGStructI 
    {
        
    }
}