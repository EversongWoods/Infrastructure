using UnityEngine;

namespace Origine.BGDatabase
{
    public interface BGFieldKeyCodeContract : BGFieldContract<KeyCode>, BGStorageI<KeyCode>, BGBinaryBulkLoaderStruct, BGStructI 
    {
        
    }
}