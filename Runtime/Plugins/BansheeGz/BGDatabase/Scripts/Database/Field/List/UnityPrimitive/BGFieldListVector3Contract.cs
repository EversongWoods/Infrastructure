using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public interface BGFieldListVector3Contract : BGFieldContract<List<Vector3>>, BGStorageI<List<Vector3>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}