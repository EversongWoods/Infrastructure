/*
<copyright file="BGMetaToolMoveDown.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaToolMoveDown : BGMetaToolA
    {
        public override string Name => "Move down";
        public override void Run(BGMetaEntity meta, Vector2 currentMousePosition)
        {
            if (BGEditorUtility.ShowInfo(meta.Index == meta.Repo.CountMeta - 1, "Meta already at the bottom")) return;
            meta.Repo.SwapMetas(meta.Index, meta.Index + 1);
            RefreshStructure(null);
        }
    }
}