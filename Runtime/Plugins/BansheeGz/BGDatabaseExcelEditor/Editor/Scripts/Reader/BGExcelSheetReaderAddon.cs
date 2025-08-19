/*
<copyright file="BGExcelSheetReaderAddon.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;
using C = Origine.BGDatabase.BGRepoConstants.AddonConstants;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcelSheetReaderAddon : BGExcelSheetReaderMetaA
    {
        public static bool ReadAddons(IWorkbook book, BGBookInfo info, BGRepo repo, BGLogger logger)
        {
            return Read(book, logger, C.SheetName, C.Fields,
                sheet => info.AddonSheet = new BGAddonSheetInfo(book.GetSheetIndex(sheet)),
                sheetInfo =>
                {
                    sheetInfo.IndexType = GetIndex(C.FieldType);
                    sheetInfo.IndexConfig = GetIndex(C.FieldConfig);
                },
                row =>
                {
                    var type = Get(row, C.FieldType);
                    if (logger.AppendWarning(string.IsNullOrEmpty(type), "Null addon type at row $. Row is skipped.", row.RowNum)) return;
                    info.AddonSheet.AddAddon(type, row.RowNum);
                    repo.Addons.Add(BGAddon.Create(type, Get(row, C.FieldConfig)));
                });
        }
    }
}