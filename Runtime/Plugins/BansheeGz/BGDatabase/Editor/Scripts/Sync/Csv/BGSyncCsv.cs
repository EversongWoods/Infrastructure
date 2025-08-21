/*
<copyright file="BGSyncCsv.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [SyncDescriptor(Name = "Csv")]
    public class BGSyncCsv : BGSync
    {
        private BGDsCsv DataSource => (BGDsCsv)DataSourceModel.DataSource;
        public override Type TypeOfDataSource => typeof(BGDsCsv);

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
            var statusContext = new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Export, BGEditorJobStatusContext.PlatformTypeEnum.Csv,
                Model.SyncName, Model.SettingsEntity);
            BGEditorJobStatusManager.OnStarted(statusContext);
            string error = null;
            try
            {
                var files = BGCsv.Export(new BGCsv.ExportRequest
                {
                    logger = logger,
                    repo = BGRepo.I,
                    settings = Model.SettingsEntity,
                    folder = DataSource.RealFolder,
                    separator = DataSource.Separator,
                });

                foreach (var file in files)
                {
                    if (BGEditorUtility.PathUnderProject(file)) AssetDatabase.ImportAsset(BGEditorUtility.GetRelativePath(file));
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
            BGEditorUtility.Throw(!Directory.Exists(((BGDsCsv)DataSourceModel.DataSource).RealFolder), "File, specified in datasource, does not exist");

            var statusContext = new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Import, BGEditorJobStatusContext.PlatformTypeEnum.Csv,
                Model.SyncName, Model.SettingsEntity);
            BGEditorJobStatusManager.OnStarted(statusContext);
            string error = null;
            try
            {
                BGCsv.Import(new BGCsv.ImportRequest
                {
                    logger = logger,
                    repo = BGRepo.I,
                    settings = Model.SettingsEntity,
                    folder = DataSource.RealFolder,
                    separator = DataSource.Separator,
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
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(ds.RealFolder), "Folder is not set!");
            BGEditorUtility.ExitIf(!Directory.Exists(ds.RealFolder), "Folder " + ds.RealFolder + " does not exist!");
            Application.OpenURL(ds.RealFolder);
        }
    }
}