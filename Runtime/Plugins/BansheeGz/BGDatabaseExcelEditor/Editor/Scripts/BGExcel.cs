/*
<copyright file="BGExcel.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using NPOI.SS.UserModel;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcel : BGSyncA
    {
        private readonly BGSyncCustomFieldValuesManager customValuesManager;
        private readonly BGSyncHeaderRowConfig headerRowConfig;
        private readonly object controller;

        public BGExcel(BGLogger logger, BGRepo mainRepo, BGMergeSettingsEntity entitySettings, BGMergeSettingsMeta metaSettings,
            BGSyncNameMapConfig nameMapConfig = null,
            BGSyncIdConfig idConfig = null, BGSyncRelationsConfig relationsConfig = null, bool printWarnings = false)
            : base(logger, mainRepo, entitySettings, metaSettings, nameMapConfig, idConfig, relationsConfig, printWarnings)
        {
        }

        public BGExcel(BGExcelServiceV3ImportTask task)
            : base(task.logger, task.repo, task.modelSettingsEntity, new BGMergeSettingsMeta(), task.nameMapConfig, task.idConfig, task.relationsConfig,
                task.printWarnings)
        {
            AssetsConfig = task.assetsConfig;
            customValuesManager = task.customValuesManager;
            headerRowConfig = task.HeaderRowConfig;
            controller = task.Controller;
        }

        public BGExcel(BGExcelServiceV3ExportTask task)
            : base(task.logger, task.repo, task.modelSettingsEntity, new BGMergeSettingsMeta(), task.nameMapConfig, task.idConfig, task.relationsConfig,
                task.printWarnings)
        {
            AssetsConfig = task.assetsConfig;
            customValuesManager = task.customValuesManager;
            headerRowConfig = task.HeaderRowConfig;
            controller = task.Controller;
        }

        public byte[] Export(byte[] content, bool useXml, bool transferRowsOrder = false)
        {
            BGExcelReader reader = null;
            byte[] result = null;
            Export(content == null, null,
                (repo, readMeta) =>
                {
                    reader = new BGExcelReader(Logger, content, useXml, NameMapConfig, new BGExcelIdResolverFactory(MainRepo, IdConfig),
                        new BGSyncRelationsResolver(RelationsConfig, IdConfig, MainRepo, Logger, PrintWarnings), PrintWarnings, customValuesManager, headerRowConfig, controller);
                    reader.ReadEntities(repo, true);
                    return null;
                },
                (transfer, repo, repoMeta) =>
                {
                    if (AssetsConfig != null && reader != null) 
                        BGExcelImageHandler.BeforeExport(new BGExcelImageProcessorBeforeExportRequest(AssetsConfig, reader.Info, reader.Book, repo, Logger));
                    
                    var resolver = new BGSyncRelationsResolver(RelationsConfig, IdConfig, MainRepo, Logger, PrintWarnings) { Repo = repo };
                    var writer = transfer
                        ? new BGExcelWriter(Logger, MainRepo, repo, repoMeta, useXml, transferRowsOrder, NameMapConfig, IdConfig, resolver, PrintWarnings, AssetsConfig, customValuesManager, headerRowConfig)
                        : new BGExcelWriter(Logger, MainRepo, repo, repoMeta, EntitySettings, MetaSettings, reader.Book, reader.Info, transferRowsOrder,
                            NameMapConfig, IdConfig, resolver, PrintWarnings, AssetsConfig, customValuesManager, headerRowConfig);
                    
                    var book = writer.Book;
                    var bookInfo = writer.BookInfo;
                    if (AssetsConfig != null) BGExcelImageHandler.Export(new BGExcelImageProcessorExportRequest(AssetsConfig, bookInfo, book, repo, Logger), useXml);
                    result = WriteWorkbook(book);
                });
            return result;
        }

        public byte[] Import(byte[] content, bool updateNewIds, bool useXml, bool transferRowsOrder = false)
        {
            if (EntitySettings.Mode == BGMergeModeEnum.Transfer && AssetsConfig != null)
                throw new Exception("Importing with mode=transfer and enabled image config is not supported, cause the Excel file does not have asset addresses!");
            
            var reader = new BGExcelReader(Logger, content, useXml, NameMapConfig, new BGExcelIdResolverFactory(MainRepo, IdConfig),
                new BGSyncRelationsResolver(RelationsConfig, IdConfig, MainRepo, Logger, PrintWarnings), PrintWarnings, customValuesManager, headerRowConfig, controller);
            Import(updateNewIds, transferRowsOrder, null,
                repo => null,
                repo => reader.ReadEntities(repo, false),
                null,
                repo => reader.Info
            );

            if (AssetsConfig != null) BGExcelImageHandler.Import(new BGExcelImageProcessorImportRequest(AssetsConfig,reader.Info, reader.Book, reader, MainRepo, Logger), useXml);

            if (!updateNewIds) return null;
            return WriteWorkbook(reader.Book);
        }

        public static byte[] WriteWorkbook(IWorkbook newBook)
        {
            using (var stream = new MemoryStream())
            {
                newBook.Write(stream);
                return stream.ToArray();
            }
        }
    }

    /*
    public interface BGExcelCellWriteProcessor
    {
        void OnWrite(ICell cell, BGField field, BGEntity entity);
    }
    */

    /*
    public interface BGExcelCellReadProcessor
    {
        void OnRead(ICell cell, BGField field, BGEntity entity);
    }
*/
}