using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public interface BGFieldListColorContract : BGFieldContract<List<Color>>, BGStorageI<List<Color>>, BGBinaryBulkLoaderClass, BGListI
    {
        
    }
}