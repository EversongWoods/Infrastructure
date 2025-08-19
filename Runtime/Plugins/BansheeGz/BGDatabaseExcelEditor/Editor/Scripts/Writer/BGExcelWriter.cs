/*
<copyright file="BGExcelWriter.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcelWriter
    {
        private readonly BGLogger logger;
        private readonly BGRepo repo;
        private readonly BGRepo sourceRepo;
        private readonly BGRepo repoMeta;
        private readonly IWorkbook book;
        private readonly BGBookInfo bookInfo;
        private readonly BGMergeSettingsEntity entitySettings;
        private readonly BGMergeSettingsMeta metaSettings;
        private readonly bool transferRowsOrder;

        private readonly BGSyncNameMapConfig nameMapConfig;
        private readonly BGSyncIdConfig idConfig;
        private readonly BGSyncRelationsResolver relationsResolver;
        private readonly bool printWarnings;

        public IWorkbook Book => book;

        public BGExcelWriter(BGLogger logger, BGRepo sourceRepo, BGRepo repo, BGRepo repoMeta, bool useXml, bool transferRowsOrder, BGSyncNameMapConfig nameMapConfig = null,
            BGSyncIdConfig idConfig = null, BGSyncRelationsResolver relationsResolver = null, bool printWarnings = false)
        {
            this.logger = logger;
            this.repo = repo;
            this.sourceRepo = sourceRepo;
            this.repoMeta = repoMeta;
            book = useXml ? (IWorkbook)new XSSFWorkbook() : new HSSFWorkbook();
            this.transferRowsOrder = transferRowsOrder;
            this.nameMapConfig = nameMapConfig;
            this.idConfig = idConfig;
            this.relationsResolver = relationsResolver;
            this.printWarnings = printWarnings;
            bookInfo = new BGBookInfo();
            Write();
        }

        public BGExcelWriter(BGLogger logger, BGRepo sourceRepo, BGRepo repo, BGRepo repoMeta, BGMergeSettingsEntity entitySettings, BGMergeSettingsMeta metaSettings, IWorkbook book,
            BGBookInfo bookInfo, bool transferRowsOrder, BGSyncNameMapConfig nameMapConfig = null, BGSyncIdConfig idConfig = null, BGSyncRelationsResolver relationsResolver = null, bool printWarnings = false)
        {
            this.logger = logger;
            this.repo = repo;
            this.sourceRepo = sourceRepo;
            this.repoMeta = repoMeta;
            this.entitySettings = entitySettings;
            this.metaSettings = metaSettings;
            this.transferRowsOrder = transferRowsOrder;
            this.book = book;
            this.nameMapConfig = nameMapConfig;
            this.idConfig = idConfig;
            this.relationsResolver = relationsResolver;
            this.printWarnings = printWarnings;
            this.bookInfo = (BGBookInfo)bookInfo.Clone();
            Write();
        }

        private void Write()
        {
            logger.Section("Writing xls file", () =>
            {
                //entities
                new BGExcelSheetWriterEntity(logger, sourceRepo, repo, book, bookInfo, entitySettings, transferRowsOrder, nameMapConfig, idConfig, relationsResolver, printWarnings).Write();

                //meta
                if (repoMeta != null)
                {
                    new BGExcelSheetWriterMeta(logger, repoMeta, book, bookInfo, metaSettings).Write();
                    new BGExcelSheetWriterField(logger, repoMeta, book, bookInfo, metaSettings).Write();
                    new BGExcelSheetWriterAddon(logger, repoMeta, book, bookInfo, metaSettings).Write();
                }
            });
        }
    }
}