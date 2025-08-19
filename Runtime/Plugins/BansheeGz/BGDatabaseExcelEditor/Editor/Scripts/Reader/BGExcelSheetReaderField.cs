/*
<copyright file="BGExcelSheetReaderField.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;
using C = Origine.BGDatabase.BGRepoConstants.FieldConstants;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcelSheetReaderField : BGExcelSheetReaderMetaA
    {
        public static bool ReadFields(IWorkbook book, BGBookInfo info, BGRepo repo, BGLogger logger)
        {
            return Read(book, logger, C.SheetName, C.Fields,
                sheet => info.FieldSheet = new BGFieldSheetInfo(book.GetSheetIndex(sheet)),
                sheetInfo =>
                {
                    sheetInfo.IndexId = GetIndex(C.FieldId);
                    sheetInfo.IndexName = GetIndex(C.FieldName);
                    sheetInfo.IndexMetaId = GetIndex(C.FieldMetaId);
                    sheetInfo.IndexType = GetIndex(C.FieldType);
                    sheetInfo.IndexSystem = GetIndex(C.FieldSystem);
                    sheetInfo.IndexAddon = GetIndex(C.FieldAddon);
                    sheetInfo.IndexDefaultValue = GetIndex(C.FieldDefaultValue);
                    sheetInfo.IndexRequired = GetIndex(C.FieldRequired);
                    sheetInfo.IndexConfig = GetIndex(C.FieldConfig);
                },
                row =>
                {
                    if (!GetId(row, C.FieldMetaId, out var metaId, s => logger.AppendWarning("Can not read field's metaId at row $: error: $", row.RowNum, s))) return;

                    var meta = repo.GetMeta(metaId);
                    if (logger.AppendWarning(meta == null, "There is no meta with id $", metaId)) return;

                    var fieldId = new BGId(Get(row, C.FieldId));
                    info.FieldSheet.AddRow(fieldId, row.RowNum);
                    BGField.Create(
                        meta, Get(row, C.FieldType), fieldId, Get(row, C.FieldName), Get(row, C.FieldConfig), GetBool(row, C.FieldSystem), Get(row, C.FieldAddon), Get(row, C.FieldDefaultValue),
                        GetBool(row, C.FieldRequired));
                });
        }
    }
}