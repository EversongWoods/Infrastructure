using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public interface BGFieldListQuaternionContract : BGFieldContract<List<Quaternion>>, BGStorageI<List<Quaternion>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}