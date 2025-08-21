/*
<copyright file="BGEditorJobStatusCallbackI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGEditorJobStatusCallbackI
    {
        void OnFinished(BGEditorJobStatusContext context);
    }
    
    public interface BGEditorJobStartedCallbackI
    {
        void OnStarted(BGEditorJobStatusContext context);
    }
    public interface BGEditorJobCompletedCallbackI
    {
        void OnCompleted(BGEditorJobCompletedContext context);
    }
}