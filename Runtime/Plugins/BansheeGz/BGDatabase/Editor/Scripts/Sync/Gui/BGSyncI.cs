/*
<copyright file="BGSyncI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial interface BGSyncI
    {
        void Gui();
        void Init(BGSyncModel model);
    }
}