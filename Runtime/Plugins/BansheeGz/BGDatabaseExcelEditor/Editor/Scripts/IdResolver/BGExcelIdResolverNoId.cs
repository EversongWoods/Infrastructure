/*
<copyright file="BGExcelIdResolverNoId.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public class BGExcelIdResolverNoId : BGExcelIdResolverA
    {
        public BGExcelIdResolverNoId(BGLogger logger) : base(logger)
        {
        }

        public override BGId ResolveId(BGExcelSheetReaderEntity reader, BGEntitySheetInfo info, IRow row)
        {
            return BGId.Empty;
        }
    }
}