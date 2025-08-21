/*
<copyright file="BGMetaToolClearEntityNames.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaToolClearEntityNames : BGMetaToolA
    {
        public override string Name => "Clear entities names";
        public override bool Comply(BGMetaEntity meta) => string.IsNullOrEmpty(meta.Addon) && !meta.System;

        public override void Run(BGMetaEntity meta, Vector2 currentMousePosition)
        {
            if (!BGEditorUtility.Confirm(
                    "Are you sure you want to clear " + meta.CountEntities + " entities names?")) return;
            meta.Repo.Events.Batch(() => meta.ForEachEntity(entity => entity.Name = null));
            BGEditorUtility.ShowInfo("$ entity names was cleared", meta.CountEntities);

        }
    }
}