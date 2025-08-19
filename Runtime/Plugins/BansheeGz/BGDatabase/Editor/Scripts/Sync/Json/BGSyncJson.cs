/*
<copyright file="BGSyncJson.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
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
            BGJson.Export(BGRepo.I, DataSource.RealPath);

            BGEditorJobStatusManager.OnFinished(new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Export, BGEditorJobStatusContext.PlatformTypeEnum.Json, Model.SyncName));
        }

        public override void RunImport(BGLogger logger)
        {
            BGEditorUtility.Throw(!File.Exists(((BGDsFileBased)DataSourceModel.DataSource).RealPath), "File, specified in datasource, does not exist");
            BGJson.Import(logger, BGRepo.I, DataSource.RealPath);

            BGEditorJobStatusManager.OnFinished(new BGEditorJobStatusContext(BGEditorJobStatusContext.OperationTypeEnum.Import, BGEditorJobStatusContext.PlatformTypeEnum.Json, Model.SyncName));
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