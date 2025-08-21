using System;

namespace Origine.BGDatabase
{
    public interface BGFieldEnumAContract : BGFieldContract<Enum>, BGFieldEnumI, BGBinaryBulkLoaderStruct , BGStructI
    {
        
    }
    public interface BGFieldEnumAContract<T> : BGFieldEnumAContract, BGFieldContract<Enum, T>
    {
        
    }
}