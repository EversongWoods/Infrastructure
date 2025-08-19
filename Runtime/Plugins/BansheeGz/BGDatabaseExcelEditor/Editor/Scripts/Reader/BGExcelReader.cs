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

        public BGSyncRelationsResolver RelationsResolver => relationsResolver;

        public IWorkbook Book => book;

        public BGBookInfo Info => info;

        public BGExcelReader(BGLogger logger, byte[] content, bool useXml)
        {
            this.logger = logger;
            logger.AppendLine("Trying to read xls file..");

            using (var stream = new MemoryStream(content))
            {
                book = useXml ? (IWorkbook)new XSSFWorkbook(stream) : new HSSFWorkbook(stream);
            }

            logger.AppendLine("Content is ok. $ sheets found", book.NumberOfSheets);
        }

        public BGExcelReader(BGLogger logger, byte[] content, bool useXml, BGSyncNameMapConfig nameMapConfig) : this(logger, content, useXml)
        {
            this.nameMapConfig = nameMapConfig;
        }

        public BGExcelReader(BGLogger logger, byte[] content, bool useXml, BGSyncNameMapConfig nameMapConfig, BGExcelIdResolverFactory idResolver) : this(logger, content, useXml, nameMapConfig)
        {
            this.idResolver = idResolver;
        }
        public BGExcelReader(BGLogger logger, byte[] content, bool useXml, BGSyncNameMapConfig nameMapConfig, BGExcelIdResolverFactory idResolver, BGSyncRelationsResolver relationsResolver, bool printWarnings) 
            : this(logger, content, useXml, nameMapConfig, idResolver)
        {
            this.relationsResolver = relationsResolver;
            this.printWarnings = printWarnings;
        }


        public BGRepo ReadMeta()
        {
            //we assume repo info in the excel
            var repo = new BGRepo();

            var invalid = !BGExcelSheetReaderMeta.ReadMetas(book, info, repo, logger)
                          | !BGExcelSheetReaderField.ReadFields(book, info, repo, logger)
                          | !BGExcelSheetReaderAddon.ReadAddons(book, info, repo, logger);

            return invalid ? null : repo;
        }

        public void ReadEntities(BGRepo repo, bool ignoreNew)
        {
            BGExcelSheetReaderEntity.ReadEntities(book, info, repo, logger, ignoreNew, nameMapConfig, idResolver, relationsResolver, printWarnings);
        }
    }
}