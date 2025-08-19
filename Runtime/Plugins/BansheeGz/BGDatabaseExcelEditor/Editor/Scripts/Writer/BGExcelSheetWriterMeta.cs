/*
<copyright file="BGExcelSheetWriterMeta.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;
using C = Origine.BGDatabase.BGRepoConstants.MetaConstants;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcelSheetWriterMeta : BGExcelSheetWriterMetaA<BGMetaSheetInfo>
    {
        protected override string SheetName => C.SheetName;

        protected override BGMetaSheetInfo Provider => bookInfo.MetaSheet;

        protected override BGMetaSheetInfo Factory
        {
            get
            {
                var info = new BGMetaSheetInfo(book.NumberOfSheets - 1);
                bookInfo.MetaSheet = info;
                return info;
            }
        }

        public BGExcelSheetWriterMeta(BGLogger logger, BGRepo repo, IWorkbook book, BGBookInfo bookInfo, BGMergeSettingsMeta settings) : base(logger, repo, book, bookInfo, settings)
        {
        }

        protected override void HeaderRow(BGMetaSheetInfo info)
        {
            info.IndexId = MapHeader(C.FieldId, info.IndexId);
            info.IndexName = MapHeader(C.FieldName, info.IndexName);
            info.IndexType = MapHeader(C.FieldType, info.IndexType);
            info.IndexSystem = MapHeader(C.FieldSystem, info.IndexSystem);
            info.IndexAddon = MapHeader(C.FieldAddon, info.IndexAddon);
            info.IndexUniqueName = MapHeader(C.FieldUniqueName, info.IndexUniqueName);
            info.IndexEmptyName = MapHeader(C.FieldEmptyName, info.IndexEmptyName);
            info.IndexSingleton = MapHeader(C.FieldSingleton, info.IndexSingleton);
            info.IndexComment = MapHeader(C.FieldComment, info.IndexComment);
            info.IndexConfig = MapHeader(C.FieldConfig, info.IndexConfig);
        }

        protected override void ValuesRows(BGMetaSheetInfo info)
        {
            repo.ForEachMeta(meta =>
            {
                if (!GetRowIndex(info, meta.Id, Adding, Updating, out var rowIndex)) return;

                Row(rowIndex, () =>
                {
                    Cell(info.IndexId, meta.Id.ToString());
                    Cell(info.IndexName, meta.Name);
                    Cell(info.IndexType, meta.GetType().FullName);
                    Cell(info.IndexSystem, meta.System);
                    Cell(info.IndexAddon, meta.Addon);
                    Cell(info.IndexUniqueName, meta.UniqueName);
                    Cell(info.IndexEmptyName, meta.EmptyName);
                    Cell(info.IndexSingleton, meta.Singleton);
                    Cell(info.IndexComment, meta.Comment);
                    Cell(info.IndexConfig, meta.ConfigToString());
                });
            });

            if (Removing) Remove(info, id => !repo.HasMeta(id));

            logger.AppendLine("$ metas are processed.", repo.CountMeta);
        }
    }
}