/*
<copyright file="BGSyncExcel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [SyncDescriptor(Name = "Excel")]
    public partial class BGSyncExcel : BGSync
    {
        private BGDsExcel DataSource => (BGDsExcel)DataSourceModel.DataSource;

        public override Type TypeOfDataSource => typeof(BGDsExcel);

        private BGExcelServiceI cachedService;

        private BGExcelServiceI Service
        {
            get
            {
                var service = BGDsExcel.Service;
                if (service == null)
                    throw new BGException(
                        "Excel integration plugin is not installed. Please install the plugin first (Plugins->Excel integration for Editor)");
                return service;
            }
        }

        protected override bool RequirePlugin(out string url, out bool pluginInstalled)
        {
            url = BGDsExcel.PluginPage;
            pluginInstalled = cachedService != null;
            if (!pluginInstalled)
            {
                cachedService = BGDsExcel.Service;
                pluginInstalled = cachedService != null;
            }

            return true;
        }

        protected override void DataSourceDetails()
        {
            if (DataSourceModel == null) return;
            var ds = DataSource;
            if (ds == null) return;
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("File: ");
                BGEditorUtility.Label(ds.RealPath);
                GUILayout.FlexibleSpace();
                var exists = File.Exists(ds.RealPath);
                if (exists)
                {
                    if (BGEditorUtility.Button(new GUIContent("Open", "Open the file in external editor"), 80)) 
                        Application.OpenURL(ds.RealPath);
                }
                else BGEditorUtility.Label("File does not exist.");
            });
        }

        public override void Open()
        {
            BGEditorUtility.ExitIf(DataSourceModel == null, "Datasource model is null");
            var ds = DataSource;
            BGEditorUtility.ExitIf(ds == null, "Datasource is null");
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(ds.RealPath), "File path is not set!");
            BGEditorUtility.ExitIf(!File.Exists(ds.RealPath), "File " + ds.RealPath + " does not exist!");
            Application.OpenURL(ds.RealPath);
        }

        public override void RunExport(BGLogger logger)
        {
            if (!DataSource.IsExportAllowed) throw new BGException("Data source for [$] job does not allow to run export!", Model.Name);

            if (DataSource.NameMapConfigEnabled && DataSource.NameMapConfig != null && DataSource.NameMapConfig.GetError(BGRepo.I) != null)
                throw new BGException("Names mapping config (Export/import->Data sources->$) has an error: $", DataSourceModel.Name,
                    DataSource.NameMapConfig.GetError(BGRepo.I));

            var useXml = BGDsExcel.UseXml(DataSource.RealPath);
            var content = File.Exists(DataSource.RealPath) ? BGSyncUtil.ReadFile(logger, DataSource.RealPath) : null;

            byte[] result;
            var service = Service;

            var statusContext = new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Export, 
                BGEditorJobStatusContext.PlatformTypeEnum.Excel, Model.SyncName, Model.SettingsEntity);
            BGEditorJobStatusManager.OnStarted(statusContext);
            string error = null;
            try
            {
                switch (service)
                {
                    case BGExcelServiceV3 v3:
                        result = v3.Export(new BGExcelServiceV3ExportTask
                        {
                            logger = logger,
                            content = content,
                            repo = BGRepo.I,
                            modelSettingsEntity = statusContext.ActualSettings,
                            transferRowsOrder = transferRowsOrder,
                            useXml = useXml,
                            nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null,
                            idConfig = DataSource.IdConfigEnabled ? DataSource.IdConfig : null,
                            relationsConfig = DataSource.RelationsConfigEnabled ? DataSource.RelationsConfig : null,
                            printWarnings = printWarnings,
                            assetsConfig = DataSource.AssetsConfigEnabled ? DataSource.AssetsConfig : null,
                            customValuesManager = BGSyncCustomValuesRegistry.GetForExport(statusContext.ActualSettings, DataSource.NestedIdsFullPath, DataSource.FormulaIdsByValue),
                            HeaderRowConfig = DataSource.HeaderRowConfigEnabled ? DataSource.HeaderRowConfig : null,
                            Controller = DataSource.Controller
                        });
                        break;
                    case BGExcelServiceV2 v2:
                        result = v2.Export(new BGExcelServiceV2ExportTask
                        {
                            logger = logger,
                            content = content,
                            repo = BGRepo.I,
                            modelSettingsEntity = statusContext.ActualSettings,
                            transferRowsOrder = transferRowsOrder,
                            useXml = useXml,
                            nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null
                        });
                        break;
                    default:
                        result = service.Export(logger, content, BGRepo.I, statusContext.ActualSettings, new BGMergeSettingsMeta(), transferRowsOrder, useXml);
                        break;
                }

                Write(logger, result);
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
            BGEditorUtility.Throw(!File.Exists(DataSource.RealPath), "File, specified in datasource, does not exist");
            BGEditorUtility.Throw(updateNewIds && IsFileLocked(new FileInfo(DataSource.RealPath)),
                "File is locked : " + DataSource.RealPath + ". When running import with updateNewIds=true, write access is required.");
            if (DataSource.NameMapConfigEnabled && DataSource.NameMapConfig != null && DataSource.NameMapConfig.GetError(BGRepo.I) != null)
                throw new BGException("Names mapping config (Export/import->Data sources->$) has an error: $", DataSourceModel.Name,
                    DataSource.NameMapConfig.GetError(BGRepo.I));


            var useXml = BGDsExcel.UseXml(DataSource.RealPath);

            var content = BGSyncUtil.ReadFile(logger, DataSource.RealPath);

            byte[] result;
            var service = Service;

            var statusContext = new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Import, BGEditorJobStatusContext.PlatformTypeEnum.Excel,
                Model.SyncName, Model.SettingsEntity);
            BGEditorJobStatusManager.OnStarted(statusContext);
            string error = null;
            try
            {
                switch (service)
                {
                    case BGExcelServiceV3 v3:
                        result = v3.Import(new BGExcelServiceV3ImportTask
                        {
                            logger = logger,
                            content = content,
                            repo = BGRepo.I,
                            modelSettingsEntity = statusContext.ActualSettings,
                            updateNewIds = updateNewIds,
                            transferRowsOrder = transferRowsOrder,
                            useXml = useXml,
                            nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null,
                            idConfig = DataSource.IdConfigEnabled ? DataSource.IdConfig : null,
                            relationsConfig = DataSource.RelationsConfigEnabled ? DataSource.RelationsConfig : null,
                            printWarnings = printWarnings,
                            assetsConfig = DataSource.AssetsConfigEnabled ? DataSource.AssetsConfig : null,
                            customValuesManager = BGSyncCustomValuesRegistry.GetForImport(statusContext.ActualSettings, DataSource.NestedIdsFullPath, DataSource.FormulaIdsByValue),
                            HeaderRowConfig = DataSource.HeaderRowConfigEnabled ? DataSource.HeaderRowConfig : null,
                            Controller = DataSource.Controller
                        });
                        break;
                    case BGExcelServiceV2 v2:
                        result = v2.Import(new BGExcelServiceV2ImportTask
                        {
                            logger = logger,
                            content = content,
                            repo = BGRepo.I,
                            modelSettingsEntity = statusContext.ActualSettings,
                            updateNewIds = updateNewIds,
                            transferRowsOrder = transferRowsOrder,
                            useXml = useXml,
                            nameMapConfig = DataSource.NameMapConfigEnabled ? DataSource.NameMapConfig : null
                        });
                        break;
                    default:
                        result = service.Import(logger, content, BGRepo.I, statusContext.ActualSettings, new BGMergeSettingsMeta(), updateNewIds, transferRowsOrder,
                            useXml);
                        break;
                }

                // var result = new BGExcel(logger, BGRepo.I, Model.SettingsEntity, new BGMergeSettingsMeta()).Import(content, updateNewIds, useXml, transferRowsOrder);
                Write(logger, result);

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

        private void Write(BGLogger logger, byte[] result)
        {
            if (result == null || result.Length <= 0) return;
            File.WriteAllBytes(DataSource.RealPath, result);
            logger.AppendLine("Written to $", DataSource.RealPath);
        }

        protected virtual bool IsFileLocked(FileInfo file)
        {
            FileStream stream = null;
            try
            {
                stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None);
            }
            catch (IOException)
            {
                //the file is unavailable because it is:
                //still being written to
                //or being processed by another thread
                //or does not exist (has already been processed)
                return true;
            }
            finally
            {
                stream?.Close();
            }

            //file is not locked
            return false;
        }
    }
}