/*
<copyright file="BGExcelImageProcessorBeforeDeleteRequest.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public class BGExcelImageProcessorBeforeExportRequest
    {
        public readonly BGSyncAssetsConfig assetsConfig;
        public readonly BGBookInfo bookInfo;
        public readonly BGRepo repo;
        public readonly IWorkbook workbook;
        public readonly BGLogger logger;

        public BGExcelImageProcessorBeforeExportRequest(BGSyncAssetsConfig assetsConfig, BGBookInfo bookInfo, IWorkbook workbook, BGRepo repo, BGLogger logger)
        {
            this.assetsConfig = assetsConfig;
            this.bookInfo = bookInfo;
            this.workbook = workbook;
            this.repo = repo;
            this.logger = logger;
        }
    }
}