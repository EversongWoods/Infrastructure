using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public interface BGFieldListVector4Contract : BGFieldContract<List<Vector4>>, BGStorageI<List<Vector4>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}