/*
<copyright file="BGExcelImageProcessorI.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGExcelImageProcessorI
    {
        void Export(BGExcelImageProcessorExportRequest request);
        void Import(BGExcelImageProcessorImportRequest request);
        void BeforeExport(BGExcelImageProcessorBeforeExportRequest request);
    }
}