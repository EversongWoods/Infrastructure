/*
<copyright file="BGExcelSheetWriterField.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;
using C = Origine.BGDatabase.BGRepoConstants.FieldConstants;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcelSheetWriterField : BGExcelSheetWriterMetaA<BGFieldSheetInfo>
    {
        public BGExcelSheetWriterField(BGLogger logger, BGRepo repo, IWorkbook book, BGBookInfo bookInfo, BGMergeSettingsMeta settings) : base(logger, repo, book, bookInfo, settings)
        {
        }

        protected override string SheetName => C.SheetName;

        protected override BGFieldSheetInfo Provider => bookInfo.FieldSheet;

        protected override BGFieldSheetInfo Factory
        {
            get
            {
                var info = new BGFieldSheetInfo(book.NumberOfSheets - 1);
                bookInfo.FieldSheet = info;
                return info;
            }
        }

        protected override void HeaderRow(BGFieldSheetInfo info)
        {
            info.IndexId = MapHeader(C.FieldId, info.IndexId);
            info.IndexName = MapHeader(C.FieldName, info.IndexName);
            info.IndexMetaId = MapHeader(C.FieldMetaId, info.IndexMetaId);
            info.IndexType = MapHeader(C.FieldType, info.IndexType);
            info.IndexSystem = MapHeader(C.FieldSystem, info.IndexSystem);
            info.IndexAddon = MapHeader(C.FieldAddon, info.IndexAddon);
            info.IndexDefaultValue = MapHeader(C.FieldDefaultValue, info.IndexDefaultValue);
            info.IndexRequired = MapHeader(C.FieldRequired, info.IndexRequired);
            info.IndexConfig = MapHeader(C.FieldConfig, info.IndexConfig);
        }

        protected override void ValuesRows(BGFieldSheetInfo info)
        {
            var count = 0;
            repo.ForEachMeta(meta =>
            {
                count += meta.CountFields;
                meta.ForEachField(field =>
                {
                    if (!GetRowIndex(info, field.Id, Adding, Updating, out var rowIndex)) return;

                    Row(rowIndex, () =>
                    {
                        Cell(info.IndexId, field.Id.ToString());
                        Cell(info.IndexName, field.Name);
                        Cell(info.IndexMetaId, field.MetaId.ToString());
                        Cell(info.IndexType, field.GetType().FullName);
                        Cell(info.IndexSystem, field.System);
                        Cell(info.IndexAddon, field.Addon);
                        Cell(info.IndexDefaultValue, field.DefaultValue);
                        Cell(info.IndexRequired, field.Required);
                        Cell(info.IndexConfig, field.ConfigToString());
                    });
                });
            });
            if (Removing) Remove(info, id => repo.FindMeta(meta => meta.HasField(id)) == null);

            logger.AppendLine("$ fields are processed.", count);
        }
    }
}