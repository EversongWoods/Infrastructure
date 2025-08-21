/*
<copyright file="BGEditorJobStatusContext.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGEditorJobStatusContext
    {
        public enum OperationTypeEnum
        {
            Import,
            Export
        }

        public enum PlatformTypeEnum
        {
            Excel,
            GoogleSheets,
            Json,
            Csv,
            ScriptableObjects,
        }

        public readonly OperationTypeEnum Operation;
        public readonly PlatformTypeEnum Platform;
        public readonly string JobName;
        public readonly BGMergeSettingsEntity OriginalSettings;
        public BGMergeSettingsEntity OverriddenSettings;
        public BGMergeSettingsEntity ActualSettings => OverriddenSettings ?? OriginalSettings;

        public BGEditorJobStatusContext(OperationTypeEnum operation, PlatformTypeEnum platform, string jobName, BGMergeSettingsEntity originalSettings)
        {
            Operation = operation;
            Platform = platform;
            JobName = jobName;
            OriginalSettings = originalSettings;
        }
    }

    public class BGEditorJobCompletedContext : BGEditorJobStatusContext
    {
        public readonly string Error;

        public BGEditorJobCompletedContext(BGEditorJobStatusContext statusContext, string error) 
            : base(statusContext.Operation, statusContext.Platform, statusContext.JobName, statusContext.OriginalSettings)
        {
            Error = error;
            OverriddenSettings = statusContext.OverriddenSettings;
        }
    }
}