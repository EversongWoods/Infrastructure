using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldEnumListContract : BGFieldContract<List<Enum>>, BGStorageI<List<Enum>>, BGBinaryBulkLoaderClass
    {
        Type EnumType { get; set; }
    }
}