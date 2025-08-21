using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public interface BGFieldListVector2Contract : BGFieldContract<List<Vector2>>, BGStorageI<List<Vector2>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}