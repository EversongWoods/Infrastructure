/*
<copyright file="BGMetaToolMoveUp.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaToolMoveUp : BGMetaToolA
    {
        public override string Name => "Move up";
        public override void Run(BGMetaEntity meta, Vector2 currentMousePosition)
        {
            if (BGEditorUtility.ShowInfo(meta.Index == 0, "Meta already on top")) return;
            meta.Repo.SwapMetas(meta.Index, meta.Index - 1);
            RefreshStructure(null);
        }
    }
}