/*
<copyright file="BGExcelImageProcessorExportRequest.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public class BGExcelImageProcessorExportRequest
    {
        public readonly BGSyncAssetsConfig assetsConfig;
        public readonly BGBookInfo bookInfo;
        public readonly IWorkbook book;
        public readonly BGRepo repo;
        public readonly BGLogger logger;

        public BGExcelImageProcessorExportRequest(BGSyncAssetsConfig assetsConfig, BGBookInfo bookInfo, IWorkbook book, BGRepo repo, BGLogger logger)
        {
            this.assetsConfig = assetsConfig;
            this.bookInfo = bookInfo;
            this.book = book;
            this.repo = repo;
            this.logger = logger;
        }
    }
}