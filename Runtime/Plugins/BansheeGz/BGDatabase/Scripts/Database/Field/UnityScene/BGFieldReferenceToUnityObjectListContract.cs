using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldReferenceToUnityObjectListContract : BGFieldContract<List<BGWithId>, BGId>, BGBinaryBulkLoaderStruct
    {
        
    }
}