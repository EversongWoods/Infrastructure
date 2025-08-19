/*
<copyright file="BGExcelIdResolverA.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGExcelIdResolverA
    {
        protected readonly BGLogger logger;

        protected BGExcelIdResolverA(BGLogger logger)
        {
            this.logger = logger;
        }

        public abstract BGId ResolveId(BGExcelSheetReaderEntity reader, BGEntitySheetInfo info, IRow row);
    }
}