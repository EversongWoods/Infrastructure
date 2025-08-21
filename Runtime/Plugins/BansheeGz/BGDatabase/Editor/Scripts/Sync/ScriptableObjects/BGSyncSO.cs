/*
<copyright file="BGSyncSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [SyncDescriptor(Name = "ScriptableObjects")]
    public class BGSyncSO : BGSync
    {
        private BGDsSO DataSource => (BGDsSO)DataSourceModel.DataSource;
        public override Type TypeOfDataSource => typeof(BGDsSO);

        protected override bool SupportIdUpdates => false;
        protected override bool SupportRowsSort => false;

        protected override void DataSourceDetails()
        {
            if (DataSourceModel == null) return;
            var ds = DataSource;
            if (ds == null) return;
            EditorGUILayout.LabelField("Folder", ds.RealFolder);
            EditorGUILayout.LabelField("Folder exists?", Directory.Exists(ds.RealFolder) ? "Yes" : "No");
        }
        
        
        public override void RunExport(BGLogger logger)
        {
            if (!DataSource.IsExportAllowed) throw new BGException("Data source for [$] job does not allow to run export!", Model.Name);
            var statusContext = new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Export, BGEditorJobStatusContext.PlatformTypeEnum.ScriptableObjects,
                Model.SyncName, Model.SettingsEntity);
            BGEditorJobStatusManager.OnStarted(statusContext);
            string error = null;
            try
            {
                new BGExportSO().Export(logger, DataSource, Model.SettingsEntity);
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
            BGEditorUtility.Throw(!Directory.Exists(((BGDsSO)DataSourceModel.DataSource).RealFolder), "File, specified in datasource, does not exist");

            var statusContext = new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Import, BGEditorJobStatusContext.PlatformTypeEnum.ScriptableObjects,
                Model.SyncName, Model.SettingsEntity);
            BGEditorJobStatusManager.OnStarted(statusContext);
            string error = null;
            try
            {
                new BGImportSO().Import(logger, DataSource, Model.SettingsEntity);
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
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(ds.RealFolder), "Folder is not set!");
            BGEditorUtility.ExitIf(!Directory.Exists(ds.RealFolder), "Folder " + ds.RealFolder + " does not exist!");
            Application.OpenURL(ds.RealFolder);
        }
    }
}