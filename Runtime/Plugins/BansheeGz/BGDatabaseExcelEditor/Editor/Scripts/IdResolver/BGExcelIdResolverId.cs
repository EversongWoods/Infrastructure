/*
<copyright file="BGExcelIdResolverId.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public class BGExcelIdResolverId : BGExcelIdResolverA
    {
        public BGExcelIdResolverId(BGLogger logger) : base(logger)
        {
        }

        public override BGId ResolveId(BGExcelSheetReaderEntity reader, BGEntitySheetInfo info, IRow row)
        {
            var entityId = BGId.Empty;
            if (info.IndexId >= 0)
                reader.ReadNotNull(row, info.IndexId, s =>
                {
                    entityId = new BGId(s);
                });

            return entityId;
        }
    }
}