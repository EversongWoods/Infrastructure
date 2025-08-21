/*
<copyright file="BGExcelImageHandler.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using NPOI.XSSF.UserModel;

namespace Origine.BGDatabase.Editor
{
    public static class BGExcelImageHandler
    {
        const string TypeName = "Origine.BGDatabase.Editor.BGExcelImageProcessor";

        private static BGExcelImageProcessorI processor;

        private static BGExcelImageProcessorI Processor
        {
            get
            {
                if (processor != null) return processor;
                var type = BGUtil.GetType(TypeName);
                if (type == null)
                    throw new Exception($"Can not find required type {TypeName}. " +
                                        $"Probably Excel.Images plugin is not installed." +
                                        $"Refer to docs at page https://www.Origine.com/BGDatabase/Downloads/EditorExcelImages for proper setup");
                processor = (BGExcelImageProcessorI)Activator.CreateInstance(type);
                return processor;
            }
        }

        public static void Export(BGExcelImageProcessorExportRequest request, bool useXml)
        {
            if (!useXml) throw new Exception("Only xlsx files are currently supported for images transfer");
            request.logger.Section("Creating images", () => Processor.Export(request));
        }

        public static void Import(BGExcelImageProcessorImportRequest request, bool useXml)
        {
            if (!useXml) throw new Exception("Only xlsx files are currently supported for images transfer");
            request.logger.Section("Images processing", () => Processor.Import(request));
        }

        public static void BeforeExport(BGExcelImageProcessorBeforeExportRequest request)
        {
            if (!(request.workbook is XSSFWorkbook)) throw new Exception("Only xlsx files are currently supported for images transfer");
            request.logger.Section("Removing images", () => Processor.BeforeExport(request));
        }
    }
}