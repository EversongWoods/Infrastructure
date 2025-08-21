using System;

namespace Origine.BGDatabase
{
    public interface BGFieldDateTimeContract : BGFieldContract<DateTime>, BGStorageI<DateTime>, BGBinaryBulkLoaderStruct , BGStructI
    {
        string CustomFormat { get; set; }
    }
}