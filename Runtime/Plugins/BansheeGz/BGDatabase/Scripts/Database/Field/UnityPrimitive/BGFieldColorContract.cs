using UnityEngine;

namespace Origine.BGDatabase
{
    public interface BGFieldColorContract : BGFieldContract<Color>, BGStorageI<Color>, BGBinaryBulkLoaderStruct , BGStructI
    {
        
    }
}