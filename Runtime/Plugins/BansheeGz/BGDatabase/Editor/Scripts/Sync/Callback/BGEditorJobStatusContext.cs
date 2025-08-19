/*
<copyright file="BGEditorJobStatusContext.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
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
            Json
        }

        public readonly OperationTypeEnum Operation;
        public readonly PlatformTypeEnum Platform;
        public readonly string JobName;

        public BGEditorJobStatusContext(OperationTypeEnum operation, PlatformTypeEnum platform, string jobName)
        {
            Operation = operation;
            Platform = platform;
            JobName = jobName;
        }
    }
}