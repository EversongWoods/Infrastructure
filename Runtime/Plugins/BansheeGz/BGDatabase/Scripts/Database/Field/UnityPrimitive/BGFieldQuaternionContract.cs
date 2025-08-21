using UnityEngine;

namespace Origine.BGDatabase
{
    public interface BGFieldQuaternionContract : BGFieldContract<Quaternion>, BGStorageI<Quaternion>, BGBinaryBulkLoaderStruct , BGStructI
    {
        
    }
}