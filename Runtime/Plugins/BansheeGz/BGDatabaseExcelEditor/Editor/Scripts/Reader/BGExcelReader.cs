/*
<copyright file="BGExcelReader.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcelReader
    {
        private readonly BGBookInfo info = new BGBookInfo();
        private readonly IWorkbook book;
        private readonly BGLogger logger;
        private readonly BGSyncNameMapConfig nameMapConfig;
        private readonly BGExcelIdResolverFactory idResolver;
        private readonly BGSyncRelationsResolver relationsResolver;
        private readonly bool printWarnings;
        private readonly BGSyncCustomFieldValuesManager customValuesManager;
        private readonly BGSyncHeaderRowConfig headerRowConfig;
        private readonly object controller;

        public BGSyncRelationsResolver RelationsResolver => relationsResolver;

        public IWorkbook Book => book;

        public BGBookInfo Info => info;

        public BGExcelReader(BGLogger logger, byte[] content, bool useXml, BGSyncNameMapConfig nameMapConfig, BGExcelIdResolverFactory idResolver, 
            BGSyncRelationsResolver relationsResolver, bool printWarnings, BGSyncCustomFieldValuesManager customValuesManager, 
            BGSyncHeaderRowConfig headerRowConfig = null, object controller = null) 
        {
            this.nameMapConfig = nameMapConfig;

            this.idResolver = idResolver;
            
            this.relationsResolver = relationsResolver;
            this.printWarnings = printWarnings;

            this.customValuesManager = customValuesManager;
            this.headerRowConfig = headerRowConfig;
            this.controller = controller;
            
            
            this.logger = logger;
            logger.AppendLine("Trying to read xls file..");

            using (var stream = new MemoryStream(content))
            {
                book = useXml ? (IWorkbook)new XSSFWorkbook(stream) : new HSSFWorkbook(stream);
            }

            logger.AppendLine("Content is ok. $ sheets found", book.NumberOfSheets);

        }

        public void ReadEntities(BGRepo repo, bool ignoreNew) 
            => BGExcelSheetReaderEntity.ReadEntities(book, info, repo, logger, ignoreNew, nameMapConfig, idResolver, relationsResolver, printWarnings,customValuesManager,headerRowConfig, controller);
    }
}