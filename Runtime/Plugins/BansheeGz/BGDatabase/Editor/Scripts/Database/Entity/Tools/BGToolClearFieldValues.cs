/*
<copyright file="BGToolClearFieldValues.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGToolClearFieldValues : BGEntityTool
    {
        private BGField field;
        private bool selectedRowsOnly;

        public override string Title => "Clear field values";

        public override string Description => "This utility clears all values for a chosen field";

        protected override Vector2 Size => new Vector2(400, 300);
        protected override bool RequireWindow => true;

        public override bool IsEnabled(BGMetaEntity meta) => !BGLocalizationUglyHacks.IsLocalesTable(meta);

        public override void Ui()
        {
            //field
            ShowField(Meta, field, f => field = f, f =>
            {
                if (f.ReadOnly) return f is BGStorable<string>;
                return true;
            });

            BGEditorUtility.Horizontal(() =>
            {
                selectedRowsOnly = EditorGUILayout.Toggle("Selected rows only", selectedRowsOnly, BGStyle.Editor_Toggle);
                GUILayout.Label("(" + Selection.Count + ") selected", BGStyle.Editor_label);
            });
        }

        public override void DoIt()
        {
            BGEditorUtility.ExitIf(field == null, "Please choose the field");
            BGEditorUtility.ExitIf(field.IsDeleted, "Please reopen the window because the context was lost");
            BGEditorUtility.ExitIf(selectedRowsOnly && Selection.Count == 0, "No rows selected");

            var repoProtection = BGAddonManagerModding.RepoProtection;
            Meta.ForEachEntity(entity => field.ClearValue(entity.Index), entity => (!selectedRowsOnly || Selection.IsSelected(entity)) &&
                                                                                   (repoProtection == null || !repoProtection.IsEditDisabled(field.MetaId, field.Id, entity.Id)));
        }

    }
}