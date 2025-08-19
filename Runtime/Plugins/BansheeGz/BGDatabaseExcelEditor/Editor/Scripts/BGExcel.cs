/*
<copyright file="BGExcel.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System.IO;
using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcel : BGSyncA
    {
        public BGExcel(BGLogger logger, BGRepo mainRepo, BGMergeSettingsEntity entitySettings, BGMergeSettingsMeta metaSettings, BGSyncNameMapConfig nameMapConfig = null,
            BGSyncIdConfig idConfig = null, BGSyncRelationsConfig relationsConfig = null, bool printWarnings = false)
            : base(logger, mainRepo, entitySettings, metaSettings, nameMapConfig, idConfig, relationsConfig, printWarnings)
        {
        }

        public byte[] Export(byte[] content, bool useXml, bool transferRowsOrder = false)
        {
            BGExcelReader reader = null;
            byte[] result = null;
            Export(content == null, null,
                (repo, readMeta) =>
                {
                    reader = new BGExcelReader(Logger, content, useXml, NameMapConfig, new BGExcelIdResolverFactory(MainRepo, IdConfig),
                        new BGSyncRelationsResolver(RelationsConfig, IdConfig, MainRepo, Logger, PrintWarnings), PrintWarnings);
                    BGRepo metaRepo = null;
                    if (readMeta) metaRepo = reader.ReadMeta();

                    reader.ReadEntities(repo, true);
                    return metaRepo;
                },
                (transfer, repo, repoMeta) =>
                {
                    var resolver = new BGSyncRelationsResolver(RelationsConfig, IdConfig, MainRepo, Logger, PrintWarnings) { Repo = repo };
                    var book = transfer
                        ? new BGExcelWriter(Logger, MainRepo, repo, repoMeta, useXml, transferRowsOrder, NameMapConfig, IdConfig, resolver, PrintWarnings).Book
                        : new BGExcelWriter(Logger, MainRepo, repo, repoMeta, EntitySettings, MetaSettings, reader.Book, reader.Info, transferRowsOrder, NameMapConfig, IdConfig, resolver, PrintWarnings).Book;

                    result = WriteWorkbook(book);
                });
            return result;
        }

        public byte[] Import(byte[] content, bool updateNewIds, bool useXml, bool transferRowsOrder = false)
        {
            var reader = new BGExcelReader(Logger, content, useXml, NameMapConfig, new BGExcelIdResolverFactory(MainRepo, IdConfig),
                new BGSyncRelationsResolver(RelationsConfig, IdConfig, MainRepo, Logger, PrintWarnings), PrintWarnings);
            Import(updateNewIds, transferRowsOrder, null,
                repo => reader.ReadMeta(),
                repo => reader.ReadEntities(repo, false),
                null,
                repo => reader.Info
            );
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