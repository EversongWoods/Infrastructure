/*
<copyright file="BGExcelSheetReaderMeta.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;
using C = Origine.BGDatabase.BGRepoConstants.MetaConstants;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcelSheetReaderMeta : BGExcelSheetReaderMetaA
    {
        public static bool ReadMetas(IWorkbook book, BGBookInfo info, BGRepo repo, BGLogger logger)
        {
            return Read(book, logger, C.SheetName, C.Fields,
                sheet => info.MetaSheet = new BGMetaSheetInfo(book.GetSheetIndex(sheet)),
                sheetInfo =>
                {
                    sheetInfo.IndexId = GetIndex(C.FieldId);
                    sheetInfo.IndexName = GetIndex(C.FieldName);
                    sheetInfo.IndexType = GetIndex(C.FieldType);
                    sheetInfo.IndexSystem = GetIndex(C.FieldSystem);
                    sheetInfo.IndexAddon = GetIndex(C.FieldAddon);
                    sheetInfo.IndexUniqueName = GetIndex(C.FieldUniqueName);
                    sheetInfo.IndexEmptyName = GetIndex(C.FieldEmptyName);
                    sheetInfo.IndexSingleton = GetIndex(C.FieldSingleton);
                    sheetInfo.IndexComment = GetIndex(C.FieldComment);
                    sheetInfo.IndexConfig = GetIndex(C.FieldConfig);
                },
                row =>
                {
                    if (!GetId(row, C.FieldId, out var metaId, s => logger.AppendWarning("Can not read meta's id at row $: error: $", row.RowNum, s))) return;

                    info.MetaSheet.AddRow(metaId, row.RowNum);
                    BGMetaEntity.Create(
                        repo, Get(row, C.FieldType), metaId, Get(row, C.FieldName), Get(row, C.FieldConfig), GetBool(row, C.FieldSystem),
                        Get(row, C.FieldAddon), GetBool(row, C.FieldUniqueName), GetBool(row, C.FieldSingleton), GetBool(row, C.FieldEmptyName)
                    );
                });
        }
    }
}