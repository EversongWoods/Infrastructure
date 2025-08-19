/*
<copyright file="BGExcelSheetReaderMetaA.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGExcelSheetReaderMetaA : BGExcelSheetReaderA
    {
        private static readonly Dictionary<string, int> Name2Column = new Dictionary<string, int>();

        protected static bool Read<T>(IWorkbook book, BGLogger logger, string sheetName, string[] keys,
            Func<ISheet, T> sheetInfoProvider, Action<T> headersProcessedAction, Action<IRow> forEachRowAction) where T : BGSheetInfoA
        {
            var success = false;
            logger.SubSection(() =>
            {
                var metaSheet = book.GetSheet(sheetName);

                if (logger.AppendWarning(metaSheet == null, "Unable to read repo: Sheet [$] is not found.", sheetName)) return;

                //sheet was found
                var sheetInfo = sheetInfoProvider(metaSheet);
                logger.AppendLine("Sheet $ was found. Trying to read header row..", sheetName);

                if (logger.AppendWarning(metaSheet.PhysicalNumberOfRows == 0, "Unable to read repo: Sheet [$] have no rows.", sheetName)) return;

                Name2Column.Clear();
                var headersRow = metaSheet.GetRow(0);
                ForEachCell(headersRow, (i, cell) =>
                {
                    if (logger.AppendWarning(cell.CellType != CellType.String, "[$]->[error:not a string],", i)) return;
                    var name = ReadAsString(cell);
                    if (logger.AppendWarning(string.IsNullOrEmpty(name), "[$]->[error:empty string],", i)) return;
                    if (logger.AppendWarning(!keys.Any(key => name.Equals(key)), "[$]->[error:unknown header $],", i, name)) return;
                    if (logger.AppendWarning(Name2Column.ContainsKey(name), "[$]->[error:duplicate header $],", i, name)) return;

                    Name2Column[name] = i;
                });
                logger.AppendLine("Header row was processed. Validating..");

                //header row was proccessed
                headersProcessedAction(sheetInfo);

                if (logger.AppendWarning(!Validate(logger, keys), "Header row is $.", "invalid")) return;

                logger.AppendLine("Header row is valid. Reading data..");

                //data valid
                var count = ForEachRowNoHeader(metaSheet, forEachRowAction);

                logger.AppendLine("$ data rows was processed. Processing finished.", count);
                Name2Column.Clear();
                success = true;
            }, "Reading ($) meta sheet", sheetName);
            return success;
        }

        protected static string Get(IRow row, string key)
        {
            return ReadAsString(row.GetCell(Name2Column[key]));
        }

        protected static bool GetBool(IRow row, string key)
        {
            return "1".Equals(ReadAsString(row.GetCell(Name2Column[key])));
        }

        protected static int GetIndex(string key)
        {
            if (!Name2Column.ContainsKey(key)) return -1;
            return Name2Column[key];
        }

        public static bool GetId(IRow row, string key, out BGId id, Action<string> error)
        {
            id = BGId.Empty;
            var idString = ReadAsString(row.GetCell(Name2Column[key]));
            if (string.IsNullOrEmpty(idString))
            {
                error("empty id");
                return false;
            }

            try
            {
                id = new BGId(idString);
            }
            catch (Exception)
            {
                error("invalid id (" + idString + ")");
                return false;
            }

            return true;
        }

        private static bool Validate(BGLogger logger, string[] headers)
        {
            //all fields are present
            if (Name2Column.Count == headers.Length) return true;
            //something wrong
            foreach (var header in headers) Validate(logger, header);
            return false;
        }

        private static void Validate(BGLogger logger, string fieldId)
        {
            logger.AppendWarning(!Name2Column.ContainsKey(fieldId), "Unable to read repo: No ($) cell in headers row.", fieldId);
        }
    }
}