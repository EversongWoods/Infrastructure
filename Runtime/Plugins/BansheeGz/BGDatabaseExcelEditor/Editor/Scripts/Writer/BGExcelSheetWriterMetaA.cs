/*
<copyright file="BGExcelSheetWriterMetaA.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGExcelSheetWriterMetaA<T> : BGExcelSheetWriterA where T : BGSheetInfoA
    {
        private readonly BGMergeSettingsMeta settings;

        protected abstract string SheetName { get; }
        protected abstract T Provider { get; }
        protected abstract T Factory { get; }

        protected bool Adding => settings == null || settings.AddMissing;

        protected bool Updating => settings == null || settings.UpdateMatching;

        protected bool Removing => settings == null || settings.RemoveOrphaned;

        protected BGExcelSheetWriterMetaA(BGLogger logger, BGRepo repo, IWorkbook book, BGBookInfo bookInfo, BGMergeSettingsMeta settings) : base(logger, repo, book, bookInfo)
        {
            this.settings = settings;
        }

        public void Write()
        {
            logger.SubSection(() =>
            {
                Sheet(SheetName,
                    settings == null || settings.Mode == BGMergeModeEnum.Transfer,
                    () => Provider,
                    () => Factory,
                    info =>
                    {
                        //header mapping 
                        logger.SubSection(() => Row(0, () => HeaderRow(info)), "Mapping for $ ", SheetName);
                        //Values
                        ValuesRows(info);
                    });
            }, "Writing ($) meta sheet", SheetName);
        }

        protected abstract void HeaderRow(T info);
        protected abstract void ValuesRows(T info);
    }
}