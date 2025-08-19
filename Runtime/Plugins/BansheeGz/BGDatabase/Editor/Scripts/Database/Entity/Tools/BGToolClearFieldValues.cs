/*
<copyright file="BGToolClearFieldValues.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGToolClearFieldValues : BGEntityTool
    {
        private int fieldIndex;
        private string fieldName;
        private bool selectedRowsOnly;

        public override string Title => "Clear field values";

        public override string Description => "This utility clears all values for a chosen field";

        protected override Vector2 Size => new Vector2(400, 300);

        public override void Ui()
        {
            //field
            var fieldList = new List<string> { "No field" };
            var meta = Meta;
            meta.ForEachField(field => fieldList.Add(field.Name), field =>
            {
                if (field.ReadOnly) return field is BGStorable<string>;
                return true;
            });

            BGEditorUtility.Popup("Field", fieldIndex, fieldList.ToArray(), newVal =>
            {
                fieldIndex = newVal;
                fieldName = fieldIndex == 0 ? null : fieldList[fieldIndex];
            });

            BGEditorUtility.Horizontal(() =>
            {
                selectedRowsOnly = EditorGUILayout.Toggle("Selected rows only", selectedRowsOnly, BGStyle.Editor_Toggle);
                GUILayout.Label("(" + Selection.Count + ") selected", BGStyle.Editor_label);
            });
        }

        public override void DoIt()
        {
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(fieldName), "Please, choose the field");
            BGEditorUtility.ExitIf(!Meta.HasField(fieldName), "Please, choose the field");
            BGEditorUtility.ExitIf(selectedRowsOnly && Selection.Count == 0, "No rows selected");

            var field = Meta.GetField(fieldName);

            var repoProtection = BGAddonManagerModding.RepoProtection;
            Meta.ForEachEntity(entity => field.ClearValue(entity.Index), entity => (!selectedRowsOnly || Selection.IsSelected(entity)) &&
                                                                                   (repoProtection == null || !repoProtection.IsEditDisabled(field.MetaId, field.Id, entity.Id)));
        }
    }
}