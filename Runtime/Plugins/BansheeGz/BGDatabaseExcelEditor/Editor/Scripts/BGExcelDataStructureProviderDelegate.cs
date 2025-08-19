/*
<copyright file="BGExcelDataStructureProviderDelegate.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using System.Globalization;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace Origine.BGDatabase.Editor
{
    public class BGExcelDataStructureProviderDelegate : BGExcelSheetReaderA
    {
        public BGSyncDataStructure Extract(BGExcelDataStructureProviderContext context)
        {
            if (context == null) throw new Exception("Context is null");
            if (context.content == null) throw new Exception("Can not read excel file- content is empty!");
            var logger = context.logger ?? new BGLogger();
            logger.AppendLine("Trying to read xls file..");

            IWorkbook book;
            using (var stream = new MemoryStream(context.content))
            {
                book = context.useXml ? (IWorkbook)new XSSFWorkbook(stream) : new HSSFWorkbook(stream);
            }

            logger.AppendLine("Content is ok. $ sheets found", book.NumberOfSheets);

            var result = new BGSyncDataStructure();
            for (var i = 0; i < book.NumberOfSheets; i++)
            {
                var sheet = book.GetSheetAt(i);
                if (sheet == null) continue;

                logger.AppendLine("Processing $ sheet", sheet.SheetName);
                var meta = new BGSyncDataStructure.BGSyncMetaData(result, sheet.SheetName);
                result.metas.Add(meta);
                if (sheet.PhysicalNumberOfRows != 0)
                {
                    var headerRow = sheet.GetRow(0);
                    if (headerRow != null)
                        ForEachCell(headerRow, (column, cell) =>
                        {
                            if (cell.CellType != CellType.String) logger.AppendWarning("Column $ skipped: header cell is not a string", column);
                            else if (string.IsNullOrEmpty(cell.StringCellValue)) logger.AppendWarning("Column $ skipped: empty header value", column);
                            else
                            {
                                if (BGBookInfo.IdHeader.Equals(cell.StringCellValue))
                                {
                                    meta.idColumn = column;
                                    logger.AppendLine("Column $ is ID column.", column);
                                }
                                else
                                {
                                    var field = new BGSyncDataStructure.BGSyncFieldData(meta, cell.StringCellValue);
                                    meta.fields.Add(field);
                                    if ("name".Equals(cell.StringCellValue)) field.fieldType = typeof(BGFieldEntityName);
                                    else field.fieldType = AssignFieldType(field, sheet, column);
                                }
                            }
                        });
                }

                logger.AppendLine("$ sheet is processed ok. Found $ fields", sheet.SheetName, meta.fields.Count);
            }

            return result;
        }

        private Type AssignFieldType(BGSyncDataStructure.BGSyncFieldData field, ISheet sheet, int column)
        {
            var boolValid = true;
            var intValid = true;
            var floatValid = true;
            var rows = 0;
            try
            {
                ForEachRowNoHeader(sheet, row =>
                {
                    ReadNotNull(row, column, s =>
                    {
                        rows++;
                        if (boolValid) boolValid = s == "0" || s == "1";
                        if (intValid) intValid = int.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out _);
                        if (floatValid) floatValid = float.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out _);

                        //not a bool/numeric value
                        if (!boolValid && !intValid && !floatValid) throw new ExitException();
                    });
                });
            }
            catch (ExitException)
            {
                //ignore
            }

            if (rows == 0) return typeof(BGFieldString);
            if (boolValid) return typeof(BGFieldBool);
            if (intValid) return typeof(BGFieldInt);
            if (floatValid) return typeof(BGFieldFloat);

            return typeof(BGFieldString);
        }

        private class ExitException : Exception
        {
        }
    }
}