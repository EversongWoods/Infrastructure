/*
<copyright file="BGExcelImageProcessorImportRequest.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public class BGExcelImageProcessorImportRequest
    {
        public readonly BGSyncAssetsConfig assetsConfig;
        public readonly IWorkbook book;
        public readonly BGBookInfo bookInfo;
        public readonly BGExcelReader reader;
        public readonly BGRepo repo;
        public readonly BGLogger logger;

        public BGExcelImageProcessorImportRequest(BGSyncAssetsConfig assetsConfig, BGBookInfo bookInfo, IWorkbook book, BGExcelReader reader, BGRepo repo, BGLogger logger)
        {
            this.assetsConfig = assetsConfig;
            this.bookInfo = bookInfo;
            this.book = book;
            this.reader = reader;
            this.repo = repo;
            this.logger = logger;
        }
    }
}