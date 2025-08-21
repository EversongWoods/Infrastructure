/*
<copyright file="BGCopyPasteProcessor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGCopyPasteProcessorI
    {
        bool IsSupported(BGField field);
        void Copy(BGField fromField, BGEntity entity);
        void Paste(BGField toField, BGEntity entity);
        void Clear(BGField fromField, BGEntity entity);
    }
}