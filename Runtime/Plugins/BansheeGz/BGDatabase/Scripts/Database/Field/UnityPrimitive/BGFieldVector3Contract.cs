using UnityEngine;

namespace Origine.BGDatabase
{
    public interface BGFieldVector3Contract : BGFieldContract<Vector3>, BGStorageI<Vector3>, BGBinaryBulkLoaderStruct , BGStructI
    {
        
    }
}