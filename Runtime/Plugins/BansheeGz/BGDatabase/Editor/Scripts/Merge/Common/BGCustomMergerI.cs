/*
<copyright file="BGCustomMergerI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGCustomMergerI
    {
        void Check(BGCustomMergerProcessContext context);
        void Process(BGCustomMergerProcessContext processContext);
        void OnSave(string path, BGRepo repo);
        void OnLoad(BGRepo repo);
    }
}