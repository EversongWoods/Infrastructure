/*
<copyright file="BGExcelSheetWriterA.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGExcelSheetWriterA
    {
        protected readonly BGLogger logger;
        protected readonly BGRepo repo;
        protected readonly IWorkbook book;
        protected readonly BGBookInfo bookInfo;
        private readonly HashSet<int> usedRows = new HashSet<int>();

        protected int currentRow;
        protected ISheet sheet;

        protected IRow row;
        protected BGSheetInfoA sheetInfo;

        public IRow IRow => row;

        public int CurrentRow
        {
            get => currentRow;
            set => currentRow = value;
        }

        public int NewCellIndex
        {
            get
            {
                var max = -1;
                foreach (var cell in row.Cells)
                    if (max < cell.ColumnIndex)
                        max = cell.ColumnIndex;
                return max + 1;
            }
        }


        protected BGExcelSheetWriterA(BGLogger logger, BGRepo repo, IWorkbook book, BGBookInfo bookInfo)
        {
            this.logger = logger;
            this.repo = repo;
            this.book = book;
            this.bookInfo = bookInfo;
        }


        public void Row(Action action) => Row(currentRow, action);

        public void Row(int index, Action action)
        {
            row = GetRow(index) ?? sheet.CreateRow(index);
            currentRow = index;
            action();
            currentRow++;
            //is this supposed to auto-height? doesn't not work
            // row.Height = -1;
        }

        public IRow GetRow(int index) => sheet.GetRow(index);

        protected void Delete(List<int> rows)
        {
            if (BGUtil.IsEmpty(rows)) return;
            rows.Sort();
            var lastRow = sheet.LastRowNum;
            for (var i = 0; i < rows.Count; i++)
            {
                var rowIndex = rows[i];
                var rownum = rowIndex - i;
//                var row = sheet.GetRow(rownum);
//                sheet.RemoveRow(row);
//                sheet.ShiftRows(rownum + 1, sheet.LastRowNum, -1);
                if (rownum < lastRow) sheet.ShiftRows(rownum + 1, lastRow, -1);
            }

            for (var i = lastRow; i > lastRow - rows.Count; i--)
            {
                var removingRow = sheet.GetRow(i);
                if (removingRow != null) sheet.RemoveRow(removingRow);
            }
        }

        protected void Cell(int index, Action<ICell> cellAction)
        {
            var cell = row.GetCell(index) ?? row.CreateCell(index);
            cellAction(cell);
        }

        protected void Cell(int index, bool value) => Cell(index, cell => cell.SetCellValue(value));

        protected void Cell(int index, double value) => Cell(index, cell => cell.SetCellValue(value));

        protected void Cell(int index, string value) => Cell(index, cell => cell.SetCellValue(value));

        protected static void Clear(ISheet sheet)
        {
            var list = new List<IRow>();
            var rowEnumerator = sheet.GetRowEnumerator();
            while (rowEnumerator.MoveNext()) list.Add((IRow)rowEnumerator.Current);

            foreach (var row in list) sheet.RemoveRow(row);
        }

        protected int MapHeader(string header, int index)
        {
            //find index
            if (index < 0)
            {
                index = NewCellIndex;
                logger.AppendLine("$ column not found. Created new column at index $", header, index);
            }
            else logger.AppendLine("$ column found at index $", header, index);

            //set value
            Cell(index, header);

            return index;
        }

        protected void Sheet<T>(string name, bool @override, Func<T> provider, Func<T> factory, Action<T> action) where T : BGSheetInfoA
        {
            currentRow = 0;

            var mySheetInfo = provider();
            if (mySheetInfo == null)
            {
                logger.AppendLine("Sheet with name $ not found. Creating a new sheet..", name);
                var duplicateName = GetDuplicateSheetName(name);
                if (duplicateName != null)
                    throw new BGException("Can not create an Excel sheet with name=$, " +
                                          "cause a sheet with the same name=$ already exists (comparison is case insensitive)", name, duplicateName);
                sheet = book.CreateSheet(name);
                mySheetInfo = factory();
            }
            else
            {
                logger.AppendLine("Found existing sheet with name $", name);
                sheet = book.GetSheetAt(mySheetInfo.SheetNumber);

                if (@override)
                {
                    Clear(sheet);
                    mySheetInfo.Clear();
                }
            }

            sheetInfo = mySheetInfo;
            usedRows.Clear();
            mySheetInfo.ForEachRow((id, index) => usedRows.Add(index));
            action(mySheetInfo);
        }

        protected void Remove(BGSheetInfoA info, Predicate<BGId> predicate)
        {
            var rowsToRemove = new List<int>();
            info.ForEachRow((id, rowIndex) =>
            {
                if (!predicate(id)) return;
                rowsToRemove.Add(rowIndex);
            });
            
            if (rowsToRemove.Count > 0)
            {
                Delete(rowsToRemove);
                foreach (var rowToRemove in rowsToRemove) info.RemoveRow(rowToRemove);
                var sorted = new List<Tuple<int, BGId>>();
                info.ForEachRow((id, rowIndex) => sorted.Add(Tuple.Create(rowIndex, id)));
                sorted.Sort((t1, t2) => t1.Item1.CompareTo(t2.Item1));
                var cursor = 0;
                var cursorValue = rowsToRemove[cursor];
                var shift = 0;
                foreach (var tuple in sorted)
                {
                    while (cursorValue <= tuple.Item1)
                    {
                        shift++;
                        cursor++;
                        if (cursor == rowsToRemove.Count)
                        {
                            cursorValue = int.MaxValue;                            
                            break;
                        }
                        cursorValue = rowsToRemove[cursor];
                    }

                    if (shift > 0)
                    {
                        info.RemoveRow(tuple.Item2);
                        info.AddRow(tuple.Item2, tuple.Item1 - shift);
                    }
                }
            }
        }

        protected virtual void BeforeDelete(List<int> rowsToRemove)
        {
        }

        public bool GetRowIndex(BGSheetInfoA info, BGId id, int startRow, bool isAdding, bool isUpdating, out int rowIndex)
        {
            rowIndex = info.GetRow(id);
            if (rowIndex == -1)
            {
                if (isAdding)
                {
                    rowIndex = GetNewRow(startRow);
                    info.AddRow(id, rowIndex);
                }
                else return false;
            }
            else if (!isUpdating) return false;

            return true;
        }

        public int GetNewRow(int startRow)
        {
            for (var i = startRow; i < 1048575; i++)
            {
                if (usedRows.Contains(i)) continue;

                var row = sheet.GetRow(i);
                if (row == null)
                {
                    usedRows.Add(i);
                    return i;
                }

                if (IsRowEmpty(row))
                {
                    usedRows.Add(i);
                    return i;
                }
            }

            throw new Exception("It looks like sheet " + sheet.SheetName + " reached the maximum number of rows = 1048575!");
            // return sheet.LastRowNum + 1;
        }
       

        private string GetDuplicateSheetName(string name)
        {
            for (var i = 0; i < book.NumberOfSheets; i++)
            {
                var sheetName = book.GetSheetName(i);
                // if (name.Equals(sheetName, StringComparison.OrdinalIgnoreCase)) return true;
                if (name.Equals(sheetName, StringComparison.InvariantCultureIgnoreCase)) return sheetName;
            }

            return null;
        }

        public static bool IsCellEmpty(IRow row, int index)
        {
            return IsCellEmpty(row.GetCell(index));
        }

        public static bool IsCellEmpty(ICell cell)
        {
            if (cell == null) return true;
            var hasValue = false;
            switch (cell.CellType)
            {
                case CellType.Unknown:
                case CellType.Blank:
                    break;
                case CellType.String:
                    hasValue = !string.IsNullOrEmpty(cell.StringCellValue);
                    break;
                case CellType.Numeric:
                case CellType.Formula:
                case CellType.Boolean:
                case CellType.Error:
                    hasValue = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(cell.CellType));
            }

            return !hasValue;
        }

        private static bool IsRowEmpty(IRow row)
        {
            var cells = row.Cells;
            if (cells == null || cells.Count == 0) return true;
            foreach (var cell in cells)
                if (!IsCellEmpty(cell))
                    return false;
            return true;
        }
    }
}