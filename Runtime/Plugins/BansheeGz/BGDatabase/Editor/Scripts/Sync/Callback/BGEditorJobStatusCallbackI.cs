/*
<copyright file="BGEditorJobStatusCallbackI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGEditorJobStatusCallbackI
    {
        void OnFinished(BGEditorJobStatusContext context);
    }
}