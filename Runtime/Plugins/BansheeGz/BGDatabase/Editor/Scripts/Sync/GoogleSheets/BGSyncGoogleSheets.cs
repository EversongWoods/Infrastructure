/*
<copyright file="BGSyncGoogleSheets.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Net;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [SyncDescriptor(Name = "GoogleSheets")]
    public partial class BGSyncGoogleSheets : BGSync
    {
        private BGGoogleSheetServiceI cachedService;

        private BGDsGoogleSheets DataSource => (BGDsGoogleSheets)DataSourceModel.DataSource;

        public override Type TypeOfDataSource => typeof(BGDsGoogleSheets);

        protected override void DataSourceDetails()
        {
            if (DataSourceModel == null) return;
            var ds = DataSource;
            if (ds == null) return;

            BGEditorUtility.Horizontal(() =>
            {
                var notSet = string.IsNullOrEmpty(ds.SpreadSheetId);
                EditorGUILayout.LabelField("SpreadsheetId",
                    (notSet ? "not set" : ds.SpreadSheetId) + " (" + ds.DataSourceType + ")" +
                    (ds.DataSourceType == BGDsGoogleSheets.DataSourceTypeEnum.APIKey || ds.DataSourceType == BGDsGoogleSheets.DataSourceTypeEnum.Anonymous
                        ? " (Readonly)"
                        : ""),
                    notSet ? BGStyle.RedText : BGStyle.Editor_label);

                using (BGUsingEditor.DisableGUI(notSet))
                {
                    if (BGEditorUtility.Button(new GUIContent("Open", "Open spreadsheet in your browser"), 60))
                        Application.OpenURL("https://docs.google.com/spreadsheets/d/" + ds.SpreadSheetId + "/view");
                }
            });
        }

        protected override bool RequirePlugin(out string url, out bool pluginInstalled)
        {
            url = "https://www.Origine.com/BGDatabase/Downloads/EditorGoogleSheets";
            pluginInstalled = cachedService != null;
            if (!pluginInstalled)
            {
                cachedService = DataSource.Service;
                pluginInstalled = cachedService != null;
            }

            return true;
        }

        public override void RunExport(BGLogger logger)
        {
            if (!DataSource.IsExportAllowed) throw new BGException("Data source for [$] job does not allow to run export!", Model.Name);
            if (DataSource.DataSourceType == BGDsGoogleSheets.DataSourceTypeEnum.Anonymous)
                throw new Exception("Your DataSource type is Anonymous (readonly). " +
                                    "Can not write to GoogleSheets with such DataSource type");
            if (DataSource.NameMapConfigEnabled && DataSource.NameMapConfig != null && DataSource.NameMapConfig.GetError(BGRepo.I) != null)
                throw new BGException("Names mapping config (Export/import->Data sources->$) has an error: $", DataSourceModel.Name,
                    DataSource.NameMapConfig.GetError(BGRepo.I));

            var service = DataSource.TryToCreateService(logger);

            var statusContext = new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Export,
                BGEditorJobStatusContext.PlatformTypeEnum.GoogleSheets, Model.SyncName, Model.SettingsEntity);
            BGEditorJobStatusManager.OnStarted(statusContext);
            string error = null;
            try
            {
                switch (service)
                {
                    case BGGoogleSheetServiceV4 v4:
                        v4.Export(new BGGoogleSheetServiceV4ExportTask
                        {
                            logger = logger,
                            repo = BGRepo.I,
                            modelSettingsEntity = statusContext.ActualSettings,
                            transferRowsOrder = transferRowsOrder,
                            nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null,
                            idConfig = DataSource.IdConfigEnabled ? DataSource.IdConfig : null,
                            relationsConfig = DataSource.RelationsConfigEnabled ? DataSource.RelationsConfig : null,
                            printWarnings = printWarnings,
                            ReadFormat = DataSource.ReadFormat,
                            ReadFormatCountry = DataSource.ReadFormatCountry,
                            WriteFormat = DataSource.WriteFormat,
                            WriteFormatCountry = DataSource.WriteFormatCountry,
                            CustomValuesManager = BGSyncCustomValuesRegistry.GetForExport(statusContext.ActualSettings, DataSource.NestedIdsFullPath, DataSource.FormulaIdsByValue),
                            HeaderRowConfig = DataSource.HeaderRowConfigEnabled ? DataSource.HeaderRowConfig : null,
                        });
                        break;
                    case BGGoogleSheetServiceV3 v3:
                        v3.Export(new BGGoogleSheetServiceV3ExportTask
                        {
                            logger = logger,
                            repo = BGRepo.I,
                            modelSettingsEntity = statusContext.ActualSettings,
                            transferRowsOrder = transferRowsOrder,
                            nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null,
                            idConfig = DataSource.IdConfigEnabled ? DataSource.IdConfig : null,
                            relationsConfig = DataSource.RelationsConfigEnabled ? DataSource.RelationsConfig : null,
                            printWarnings = printWarnings
                        });
                        break;
                    case BGGoogleSheetServiceV2 v2:
                        v2.Export(new BGGoogleSheetServiceV2ExportTask
                        {
                            logger = logger,
                            repo = BGRepo.I,
                            modelSettingsEntity = statusContext.ActualSettings,
                            transferRowsOrder = transferRowsOrder,
                            nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null
                        });
                        break;
                    default:
                        service.Export(logger, BGRepo.I, statusContext.ActualSettings, new BGMergeSettingsMeta(), transferRowsOrder);
                        break;
                }

                BGEditorJobStatusManager.OnFinished(statusContext);
            }
            catch (Exception e)
            {
                error = e.Message ?? "Unknown error";
                throw;
            }
            finally
            {
                BGEditorJobStatusManager.OnCompleted(new BGEditorJobCompletedContext(statusContext, error));
            }
        }

        public override void RunImport(BGLogger logger)
        {
            if (!DataSource.IsImportAllowed) throw new BGException("Data source for [$] job does not allow to run import!", Model.Name);
            if (DataSource.NameMapConfigEnabled && DataSource.NameMapConfig != null && DataSource.NameMapConfig.GetError(BGRepo.I) != null)
                throw new BGException("Names mapping config (Export/import->Data sources->$) has an error: $", DataSourceModel.Name,
                    DataSource.NameMapConfig.GetError(BGRepo.I));

            var statusContext = new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Import,
                BGEditorJobStatusContext.PlatformTypeEnum.GoogleSheets, Model.SyncName, Model.SettingsEntity);
            BGEditorJobStatusManager.OnStarted(statusContext);
            string error = null;
            try
            {
                if (DataSource.DataSourceType == BGDsGoogleSheets.DataSourceTypeEnum.Anonymous) ImportAnonymous(logger);
                else
                {
                    var service = DataSource.TryToCreateService(logger);
                    switch (service)
                    {
                        case BGGoogleSheetServiceV4 v4:
                            v4.Import(new BGGoogleSheetServiceV4ImportTask
                            {
                                logger = logger,
                                repo = BGRepo.I,
                                modelSettingsEntity = statusContext.ActualSettings,
                                updateNewIds = updateNewIds,
                                transferRowsOrder = transferRowsOrder,
                                nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null,
                                idConfig = DataSource.IdConfigEnabled ? DataSource.IdConfig : null,
                                relationsConfig = DataSource.RelationsConfigEnabled ? DataSource.RelationsConfig : null,
                                printWarnings = printWarnings,
                                ReadFormat = DataSource.ReadFormat,
                                FloatingFormatCountry = DataSource.ReadFormatCountry,
                                CustomValuesManager = BGSyncCustomValuesRegistry.GetForImport(statusContext.ActualSettings, DataSource.NestedIdsFullPath, DataSource.FormulaIdsByValue),
                                HeaderRowConfig = DataSource.HeaderRowConfigEnabled ? DataSource.HeaderRowConfig : null,
                            });
                            break;
                        case BGGoogleSheetServiceV3 v3:
                            v3.Import(new BGGoogleSheetServiceV3ImportTask
                            {
                                logger = logger,
                                repo = BGRepo.I,
                                modelSettingsEntity = statusContext.ActualSettings,
                                updateNewIds = updateNewIds,
                                transferRowsOrder = transferRowsOrder,
                                nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null,
                                idConfig = DataSource.IdConfigEnabled ? DataSource.IdConfig : null,
                                relationsConfig = DataSource.RelationsConfigEnabled ? DataSource.RelationsConfig : null,
                                printWarnings = printWarnings
                            });
                            break;
                        case BGGoogleSheetServiceV2 v2:
                            v2.Import(new BGGoogleSheetServiceV2ImportTask
                            {
                                logger = logger,
                                repo = BGRepo.I,
                                modelSettingsEntity = statusContext.ActualSettings,
                                updateNewIds = updateNewIds,
                                transferRowsOrder = transferRowsOrder,
                                nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null
                            });
                            break;
                        default:
                            service.Import(logger, BGRepo.I, statusContext.ActualSettings, new BGMergeSettingsMeta(), updateNewIds, transferRowsOrder);
                            break;
                    }
                }

                BGEditorJobStatusManager.OnFinished(statusContext);
            }
            catch (Exception e)
            {
                error = e.Message ?? "Unknown error";
                throw;
            }
            finally
            {
                BGEditorJobStatusManager.OnCompleted(new BGEditorJobCompletedContext(statusContext, error));
            }
        }

        public override void Open()
        {
            BGEditorUtility.ExitIf(DataSourceModel == null, "Datasource model is null");
            var ds = DataSource;
            BGEditorUtility.ExitIf(ds == null, "Datasource is null");
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(ds.SpreadSheetId), "Spreadsheet is not set!");
            Application.OpenURL("https://docs.google.com/spreadsheets/d/" + ds.SpreadSheetId + "/view");
        }

        private void ImportAnonymous(BGLogger logger)
        {
            if (updateNewIds)
                throw new Exception("Your DataSource type is Anonymous (readonly). " +
                                    "You toggled on 'update new Ids on import' parameter on, which means you need write access. " +
                                    "Either turn off this toggle or choose another DataSource type.");

            var excelService = BGDsExcel.Service;
            if (excelService == null)
                throw new Exception(
                    "Anonymous data source requires Excel plugin to be installed. Install Excel plugin (Plugins->Excel integration for Editor)");
            byte[] content = null;
            logger.Section("Downloading xlsx file", () =>
            {
                var url = BGUtil.Format("https://docs.google.com/spreadsheets/d/$/export", DataSource.SpreadSheetId);
                logger.AppendLine("URL=" + url);
                var client = new WebClient();
                var old = ServicePointManager.ServerCertificateValidationCallback;
                try
                {
                    ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;
                    content = client.DownloadData(url);
                }
                finally
                {
                    ServicePointManager.ServerCertificateValidationCallback = old;
                }
            });
            if (content == null || content.Length == 0) throw new BGException("downloaded data is empty!");
            if (excelService is BGExcelServiceV2 v2)
                v2.Import(new BGExcelServiceV2ImportTask
                {
                    logger = logger,
                    content = content,
                    repo = BGRepo.I,
                    modelSettingsEntity = Model.SettingsEntity,
                    updateNewIds = updateNewIds,
                    transferRowsOrder = transferRowsOrder,
                    useXml = true,
                    nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null
                });
            else
            {
                if (DataSource.NameMapConfigEnabled)
                    throw new Exception("Name mapping config usage requires Excel plugin with name mapping support. " +
                                        "Upgrade Excel plugin (Plugins->Excel integration for Editor) to the latest version");
                excelService.Import(logger, content, BGRepo.I, Model.SettingsEntity, Model.SettingsMeta, updateNewIds, transferRowsOrder, true);
            }


            /*
            var excel = new BGExcel(logger, BGRepo.I, Model.SettingsEntity, Model.SettingsMeta);
            var reader = new BGExcelReader(logger, content, true);
            excel.Import(updateNewIds, transferRowsOrder, null,
                repo => reader.ReadMeta(),
                repo => reader.ReadEntities(repo, false),
                null,
                repo => reader.Info
            );
            */
        }
    }
}