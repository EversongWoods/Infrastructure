/*
<copyright file="BGSyncJson.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [SyncDescriptor(Name = "Json")]
    public partial class BGSyncJson : BGSync
    {
        private BGDsJson DataSource => (BGDsJson)DataSourceModel.DataSource;

        public override Type TypeOfDataSource => typeof(BGDsJson);

        protected override void DataSourceDetails()
        {
            if (DataSourceModel == null) return;
            var ds = DataSource;
            if (ds == null) return;
            EditorGUILayout.LabelField("File", ds.RealPath);
            EditorGUILayout.LabelField("File exists?", File.Exists(ds.RealPath) ? "Yes" : "No");
        }

        public override void RunExport(BGLogger logger)
        {
            if (!DataSource.IsExportAllowed) throw new BGException("Data source for [$] job does not allow to run export!", Model.Name);
            var statusContext = new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Export, BGEditorJobStatusContext.PlatformTypeEnum.Json,
                Model.SyncName, Model.SettingsEntity);
            BGEditorJobStatusManager.OnStarted(statusContext);
            string error = null;
            try
            {
                BGJson.Export(BGRepo.I, DataSource.RealPath, new BGJson.ExportRequest
                {
                    skipData = false,
                    removeSensitive = false,
                    format = DataSource.Format,
                    mode = DataSource.Mode,
                    metaFilter = DataSource
                });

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
            BGEditorUtility.Throw(!File.Exists(((BGDsFileBased)DataSourceModel.DataSource).RealPath), "File, specified in datasource, does not exist");

            var statusContext = new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Import, BGEditorJobStatusContext.PlatformTypeEnum.Json,
                Model.SyncName, Model.SettingsEntity);
            BGEditorJobStatusManager.OnStarted(statusContext);
            string error = null;
            try
            {
                BGJson.Import(BGRepo.I, DataSource.RealPath, new BGJson.ImportRequest
                {
                    logger = logger,
                    skipData = false,
                    removeSensitive = false,
                    format = DataSource.Format,
                    mode = DataSource.Mode,
                    metaFilter = DataSource
                });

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
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(ds.RealPath), "File path is not set!");
            BGEditorUtility.ExitIf(!File.Exists(ds.RealPath), "File " + ds.RealPath + " does not exist!");
            Application.OpenURL(ds.RealPath);
        }
    }
}