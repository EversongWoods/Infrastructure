/*
<copyright file="BGExcelSheetWriterAddon.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using NPOI.SS.UserModel;
using C = Origine.BGDatabase.BGRepoConstants.AddonConstants;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcelSheetWriterAddon : BGExcelSheetWriterMetaA<BGAddonSheetInfo>
    {
        protected override string SheetName => C.SheetName;

        protected override BGAddonSheetInfo Provider => bookInfo.AddonSheet;

        protected override BGAddonSheetInfo Factory
        {
            get
            {
                var info = new BGAddonSheetInfo(book.NumberOfSheets - 1);
                bookInfo.AddonSheet = info;
                return info;
            }
        }

        public BGExcelSheetWriterAddon(BGLogger logger, BGRepo repo, IWorkbook book, BGBookInfo bookInfo, BGMergeSettingsMeta settings) : base(logger, repo, book, bookInfo, settings)
        {
        }

        protected override void HeaderRow(BGAddonSheetInfo info)
        {
            info.IndexType = MapHeader(C.FieldType, info.IndexType);
            info.IndexConfig = MapHeader(C.FieldConfig, info.IndexConfig);
        }

        protected override void ValuesRows(BGAddonSheetInfo info)
        {
            repo.Addons.ForEachAddon(addon =>
            {
                var rowIndex = info.GetAddonRow(addon.GetType().FullName);
                if (rowIndex == -1)
                {
                    if (Adding) rowIndex = NewRow;
                    else return;
                }
                else if (!Updating) return;

                Row(rowIndex, () =>
                {
                    Cell(info.IndexType, addon.GetType().FullName);
                    Cell(info.IndexConfig, addon.ConfigToString());
                });
            });

            if (Removing)
            {
                var rowsToRemove = new List<int>();
                info.ForEachAddon((type, rowIndex) =>
                {
                    var clazz = BGUtil.GetType(type);
                    if (clazz != null && repo.Addons.Has(clazz)) return;
                    rowsToRemove.Add(rowIndex);
                });
                Delete(rowsToRemove);
            }

            logger.AppendLine("$ addons are processed.", repo.Addons.Count);
        }
    }
}