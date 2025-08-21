/*
<copyright file="BGExcelSheetReaderEntity.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using NPOI.SS.UserModel;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGExcelSheetReaderEntity : BGExcelSheetReaderA
    {
        //================================================================================================
        //                                              Static
        //================================================================================================

        public static void ReadEntities(IWorkbook book, BGBookInfo info, BGRepo repo, BGLogger logger, bool ignoreNew) => ReadEntities(book, info, repo, logger, ignoreNew, null);

        public static void ReadEntities(IWorkbook book, BGBookInfo info, BGRepo repo, BGLogger logger, bool ignoreNew, BGSyncNameMapConfig nameMapConfig) =>
            ReadEntities(book, info, repo, logger, ignoreNew, nameMapConfig, null);

        public static void ReadEntities(IWorkbook book, BGBookInfo info, BGRepo repo, BGLogger logger, bool ignoreNew, BGSyncNameMapConfig nameMapConfig, BGExcelIdResolverFactory IdResolverFactory) =>
            ReadEntities(book, info, repo, logger, ignoreNew, nameMapConfig, IdResolverFactory, null, false, null);

        public static void ReadEntities(IWorkbook book, BGBookInfo info, BGRepo repo, BGLogger logger, bool ignoreNew,
            BGSyncNameMapConfig nameMapConfig, BGExcelIdResolverFactory IdResolverFactory,
            BGSyncRelationsResolver relationsResolver, bool printWarnings,
            BGSyncCustomFieldValuesManager customValuesManager, BGSyncHeaderRowConfig headerRowConfig = null,
            object controller = null)
        {
            logger.AppendLine("Reading entities: iterating sheets..");
            var readers = new List<BGExcelSheetReaderEntity>();
            for (var i = 0; i < book.NumberOfSheets; i++)
            {
                var sheet = book.GetSheetAt(i);

                if (BGSyncUtil.AppendWarning(logger, printWarnings, string.IsNullOrEmpty(sheet.SheetName), "Sheet with empty name at index $", i)) continue;

                //skip meta sheets
                if (sheet.SheetName.Equals(BGRepoConstants.MetaConstants.SheetName)
                    || sheet.SheetName.Equals(BGRepoConstants.FieldConstants.SheetName)
                    || sheet.SheetName.Equals(BGRepoConstants.AddonConstants.SheetName)) continue;

                logger.SubSection(() =>
                {
                    var meta = nameMapConfig == null ? repo[sheet.SheetName] : nameMapConfig.Map(repo, sheet.SheetName);
                    if (BGSyncUtil.AppendWarning(logger, printWarnings, meta == null, "Sheet [$] is skipped. No meta with such name found or no proper mapping.", sheet.SheetName)) return;
                    if (BGSyncUtil.AppendWarning(logger, printWarnings, info.HasEntitySheet(meta.Id), "Sheet [$] is skipped. Duplicate name, meta [$] was already been processed.", sheet.SheetName,
                            meta.Name)) return;

                    BGExcelSheetReaderEntity reader;
                    if (sheet.PhysicalNumberOfRows == 0)
                    {
                        logger.AppendLine("Sheet [$] is mapped ok to [$] meta, but no rows found.", sheet.SheetName, meta.Name);
                        reader = new BGExcelSheetReaderEntity(i, meta, ignoreNew, sheet.SheetName);
                    }
                    else
                    {
                        logger.AppendLine("Sheet [$] is mapped ok to [$] meta. $ rows found.", sheet.SheetName, meta.Name, sheet.LastRowNum + 1);
                        var headersRow = sheet.GetRow(BGSyncHeaderRowConfig.GetHeaderRow(headerRowConfig, meta.Id) - 1);
                        reader = new BGExcelSheetReaderEntity(i, meta, ignoreNew, headersRow, logger, sheet.SheetName, nameMapConfig,
                            IdResolverFactory == null
                                ? new BGExcelIdResolverId(logger)
                                : IdResolverFactory.Create(meta.Id, logger, printWarnings),
                            printWarnings, customValuesManager, controller
                        );
                    }

                    readers.Add(reader);
                    info.AddEntitySheet(meta.Id, reader.Info);

                    if (BGSyncUtil.AppendWarning(logger, printWarnings, !reader.Info.HasAnyData, "No columns found for Sheet [$].", sheet.SheetName)) return;

                    logger.AppendLine("Read $ rows. $ existing entities. $ new entities. $ rows are skipped.",
                        reader.RowsCount, reader.RowsExistingCount, reader.RowsNewCount, reader.RowsCount - reader.RowsExistingCount - reader.RowsNewCount);
                }, "Reading sheet $", sheet.SheetName);
            }

            logger.SubSection(() =>
            {
                foreach (var reader in readers) reader.FlushData();
                if (relationsResolver != null) relationsResolver.Repo = repo;
                foreach (var reader in readers) reader.FlushRelations(relationsResolver);
            }, "Flushing data to database");
        }

        //================================================================================================
        //                                              Fields
        //================================================================================================

        private readonly BGMetaEntity meta;
        private readonly BGEntitySheetInfo info;
        private readonly BGLogger logger;
        private readonly bool ignoreNew;
        private readonly BGExcelIdResolverA idResolver;
        private readonly bool printWarnings;

        private readonly BGEntitySheetDataInfo data;
        public int RowsCount;
        public int RowsNewCount;
        public int RowsExistingCount;

        public BGEntitySheetInfo Info => info;

        //================================================================================================
        //                                              Constructors
        //================================================================================================

        public BGExcelSheetReaderEntity(int sheetNumber, BGMetaEntity meta, bool ignoreNew, string sheetName)
        {
            this.meta = meta;
            this.ignoreNew = ignoreNew;
            info = new BGEntitySheetInfo(meta.Id, meta.Name, sheetNumber) { SheetName = sheetName ?? meta.Name };
        }

        //this is an old constructor which was not removed to keep compatibility with existing code
        public BGExcelSheetReaderEntity(int sheetNumber, BGMetaEntity meta, bool ignoreNew, IRow headersRow, BGLogger logger)
            : this(sheetNumber, meta, ignoreNew, headersRow, logger, null, null)
        {
        }

        //this is an old constructor which was not removed to keep compatibility with existing code
        public BGExcelSheetReaderEntity(int sheetNumber, BGMetaEntity meta, bool ignoreNew, IRow headersRow, BGLogger logger, string sheetName, BGSyncNameMapConfig nameMapConfig)
            : this(sheetNumber, meta, ignoreNew, headersRow, logger, sheetName, nameMapConfig, null)
        {
        }

        //this is an old constructor which was not removed to keep compatibility with existing code
        public BGExcelSheetReaderEntity(int sheetNumber, BGMetaEntity meta, bool ignoreNew, IRow headersRow, BGLogger logger, string sheetName, BGSyncNameMapConfig nameMapConfig,
            BGExcelIdResolverA idResolver)
            : this(sheetNumber, meta, ignoreNew, headersRow, logger, sheetName, nameMapConfig, idResolver, false, null, null)
        {
        }

        public BGExcelSheetReaderEntity(int sheetNumber, BGMetaEntity meta, bool ignoreNew, IRow headersRow, BGLogger logger, string sheetName, BGSyncNameMapConfig nameMapConfig,
            BGExcelIdResolverA idResolver, bool printWarnings, BGSyncCustomFieldValuesManager customValuesManager, object controller = null) : this(sheetNumber, meta, ignoreNew, sheetName)
        {
            this.idResolver = idResolver ?? new BGExcelIdResolverId(logger);
            this.logger = logger;
            this.printWarnings = printWarnings;

            if (headersRow == null) return;

            logger.SubSection(() =>
            {
                info.PhysicalColumnCount = headersRow.Cells.Count;

                ForEachCell(headersRow, (i, cell) =>
                {
                    string name;
                    if (cell.CellType == CellType.Formula)
                    {
                        if (BGSyncUtil.AppendWarning(logger, printWarnings, cell.CachedFormulaResultType != CellType.String,
                                "[$]->[header error: header is formula, but formula type is not a string (type=$)],",
                                i, cell.CachedFormulaResultType.ToString())) return;
                        name = cell.StringCellValue;
                    }
                    else
                    {
                        if (BGSyncUtil.AppendWarning(logger, printWarnings, cell.CellType != CellType.String, "[$]->[header error: not a string and not a formula],", i)) return;
                        name = cell.StringCellValue;
                    }

                    var index = cell.ColumnIndex;

                    if (BGSyncUtil.AppendWarning(logger, printWarnings, string.IsNullOrEmpty(name), "[$]->[header error: empty string],", i)) return;

                    switch (name)
                    {
                        case BGBookInfo.IdHeader:
                            //id
                            logger.AppendLine("[column #$ $]->[_id],", i, BGBookInfo.IdHeader);
                            info.IndexId = index;
                            break;
                        default:

                            var field = nameMapConfig == null ? meta.GetField(name, false) : nameMapConfig.Map(meta, name);

                            if (BGSyncUtil.AppendWarning(logger, printWarnings, field == null, "[column #$ $]->[warning: no field with such name or no proper mapping- skipping,", i, name)) return;

                            logger.AppendLine("[column #$ $]->[$],", i, name, field.Name);
                            info.AddField(field.Id, index);
                            break;
                    }
                });
            }, "Mapping for [$]", meta.Name);

            //did not manage to map a single field
            if (!Info.HasAnyData) return;

            //read data
            var rowFilter = controller as BGExcelRowFilter;
            var columns = Info.GetFieldsInfo(meta);
            data = new BGEntitySheetDataInfo(BGEntitySheetInfo.GetFieldsArray(columns), customValuesManager);
            ForEachRow(headersRow.Sheet, headersRow.RowNum + 1, row =>
            {
                if (row == null) return;
                if (row.RowNum == 0) return;

                RowsCount++;

                //should be filtered?
                if (rowFilter?.ShouldTheRowBeExcluded(BGExcelRowFilterRequest.GetInstance(sheetName, meta, row)) ?? false) return;

                //----------- id
                BGId entityId;
                try
                {
                    entityId = idResolver.ResolveId(this, info, row);
                }
                catch (Exception e)
                {
                    BGSyncUtil.AppendWarning(logger, printWarnings, "Exception while trying to fetch entity's id, row number=$. Error=$", row.RowNum, e.Message);
                    throw new ExitException();
                }

                if (!entityId.IsEmpty)
                {
                    //entity id is found
                    if (info.HasRow(entityId))
                    {
                        //duplicate entity
                        BGSyncUtil.AppendWarning(logger, printWarnings, "Duplicate entity found. id=$", entityId);
                        throw new ExitException();
                    }

                    info.AddRow(entityId, row.RowNum);
                }
                else
                {
                    //entity id is not set- we assume it's a new row
                    if (ignoreNew) return;

                    // do not remove It! this branch is executed if field ID cell value is empty- we need to ignore such rows! 
                    if (idResolver is BGExcelIdFieldResolverI) return;

                    // we need to find at least one non empty cell- otherwise ignore it
                    if (IsRowEmpty(row)) return;
                }

                //counters
                if (entityId.IsEmpty) RowsNewCount++;
                else RowsExistingCount++;

                //------ fields
                var rowsData = new string[columns.Count];
                for (var i = 0; i < columns.Count; i++)
                {
                    var (field, column) = columns[i];
                    rowsData[i] = ReadAsString(row.GetCell(column));
                }

                data.AddRow(new BGEntitySheetDataInfo.RowData(entityId, rowsData, row));
            });
        }

        private void FlushData()
        {
            if (data == null) return;

            //rows
            for (var i = 0; i < data.RowsCount; i++)
            {
                var rowsData = data.GetRow(i);
                var entity = EnsureEntity((IRow)rowsData.ExtraData, rowsData);

                //fields
                for (var j = 0; j < data.FieldsCount; j++)
                {
                    var field = data.GetField(j);
                    if (field is BGAbstractRelationI) continue;
                    var value = rowsData.GetValue(j);
                    if (string.IsNullOrEmpty(value)) continue;
                    var fieldParser = data.GetFieldValueParser(j);
                    if (fieldParser != null)
                    {
                        fieldParser.ToDatabase(entity, value, null);
                        continue;
                    }

                    try
                    {
                        BGUtil.FromString(field, entity.Index, value);
                    }
                    catch (Exception e)
                    {
                        BGSyncUtil.AppendWarning(logger, printWarnings, "Can not fetch field $ value for entity with id=$. Value=$. Error=$", field.Name, rowsData.EntityId, value, e.Message);
                    }
                }
            }
        }

        private void FlushRelations(BGSyncRelationsResolver relationsResolver)
        {
            if (data == null) return;

            //fields
            for (var j = 0; j < data.FieldsCount; j++)
            {
                var field = data.GetField(j);
                if (!(field is BGAbstractRelationI)) continue;

                var resolver = relationsResolver.GetResolver(field);

                //rows
                for (var i = 0; i < data.RowsCount; i++)
                {
                    var rowsData = data.GetRow(i);
                    var value = rowsData.GetValue(j);
                    if (string.IsNullOrEmpty(value)) continue;
                    var fieldParser = data.GetFieldValueParser(j);
                    if (fieldParser != null)
                    {
                        fieldParser.ToDatabase(field.Meta.GetEntity(i), value, null);
                        continue;
                    }

                    try
                    {
                        resolver.ToDatabase(i, value);
                    }
                    catch (Exception e)
                    {
                        BGSyncUtil.AppendWarning(logger, printWarnings, "Can not fetch field $ value for entity with id=$. Value=$. Error=$", field.Name, rowsData.EntityId, value, e.Message);
                    }
                }
            }
        }

        //================================================================================================
        //                                              utilities
        //================================================================================================

        private bool IsRowEmpty(IRow row)
        {
            //this is not optimal - but we can not change it without changing BGDatabase package
            var hasValue = false;
            info.ForEachField((id, index) =>
            {
                if (hasValue) return;
                hasValue = !BGExcelSheetWriterA.IsCellEmpty(row, index);
            });
            return !hasValue;
        }

        private BGEntity EnsureEntity(IRow row, BGEntitySheetDataInfo.RowData rowsData)
        {
            // create an entity if required
            BGEntity entity;
            //--------------------  existing entity
            if (!rowsData.EntityId.IsEmpty) entity = meta.NewEntity(rowsData.EntityId);
            else
            {
                //-------------------- new entity
                entity = meta.NewEntity();
                rowsData.EntityId = entity.Id;
                if (info.IndexId >= 0)
                {
                    //update id if id column exists
                    var idCell = row.GetCell(info.IndexId) ?? row.CreateCell(info.IndexId);
                    idCell.SetCellType(CellType.String);
                    idCell.SetCellValue(entity.Id.ToString());
                }
            }

            rowsData.Entity = entity;
            return entity;
        }
    }
}