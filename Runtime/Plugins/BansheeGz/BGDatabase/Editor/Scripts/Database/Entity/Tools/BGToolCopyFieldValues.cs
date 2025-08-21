/*
<copyright file="BGToolCopyFieldValues.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


/*
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGToolCopyFieldValues : BGEntityTool
    {
        private BGField fromField;
        private BGField toField;

        private bool selectedRowsOnly;
        private BGModdingRepoProtection repoProtection;


        public override string Title => "Copy field values";

        public override string Description => "This utility copy all values from a field to another field. Both fields should have the same value type";

        protected override bool RequireWindow => true;
        protected override Vector2 Size => new Vector2(400, 300);

        public override bool IsEnabled(BGMetaEntity meta) => !BGLocalizationUglyHacks.IsLocalesTable(meta);
        
        public override void Ui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                selectedRowsOnly = EditorGUILayout.Toggle("Selected rows only", selectedRowsOnly, BGStyle.Editor_Toggle);
                GUILayout.Label("(" + Selection.Count + ") selected", BGStyle.Editor_label);
            });
            //--------------------------  from field
            ShowField(Meta, fromField, f =>
            {
                fromField = f;
                toField = null;
            }, f =>
            {
                if (f.ReadOnly) return f is BGStorable<string>;
                return true;
            }, "From field");

            //--------------------------  to field
            using (BGUsingEditor.DisableGUI(fromField == null))
            {
                ShowField(Meta, toField, f => toField = f, f =>
                {
                    if (f.ValueType != fromField.ValueType) return false;
                    if (f.Id == fromField.Id) return false;
                    if (f.ReadOnly) return f is BGStorable<string>;
                    if (f is BGFieldNested || BGLocalizationEditorUglyHacks.ExcludedFromBatchUpdate(f)) return false;
                    if (f is BGAbstractRelationI) return false;
                    return true;
                }, "To field");
            }
        }

        public override void DoIt()
        {
            BGEditorUtility.ExitIf(fromField == null, "Please choose 'from field'");
            BGEditorUtility.ExitIf(!Meta.HasField(fromField.Id), "Please choose 'from field'");

            BGEditorUtility.ExitIf(toField == null, "Please choose 'to field'");
            BGEditorUtility.ExitIf(!Meta.HasField(toField.Id), "Please choose 'to field'");
            BGEditorUtility.ExitIf(selectedRowsOnly && Selection.Count == 0, "No rows selected");

            repoProtection = BGAddonManagerModding.RepoProtection;
            if (fromField.GetType() == toField.GetType())
            {
                Meta.ForEachEntity(entity => toField.CopyValue(fromField, entity.Id, entity.Index, entity.Id), FilterEntity);
                BGEditorUtility.FireAnyChangeAndMarkDirtyKeysAndIndexes(Meta.Repo);
            }
            else
            {
                if (fromField.ValueType == typeof(string) && fromField is BGField<string> fromFieldString && toField is BGField<string> toFieldString)
                {
                    Meta.ForEachEntity(entity => toFieldString[entity.Index] = fromFieldString[entity.Index], FilterEntity);
                }
                else if (fromField is BGStorable<string> fromFieldCasted && toField is BGStorable<string> toFieldCasted)
                {
                    Meta.ForEachEntity(entity => toFieldCasted.SetStoredValue(entity.Index, fromFieldCasted.GetStoredValue(entity.Index)), FilterEntity);
                    BGEditorUtility.FireAnyChangeAndMarkDirtyKeysAndIndexes(Meta.Repo);
                }
                else BGEditorUtility.Exit("Oops. It looks like copying from $ to $ fields is not currently supported", fromField.GetType().Name, toField.GetType().Name);
            }
        }

        private bool FilterEntity(BGEntity entity)
        {
            return (!selectedRowsOnly || Selection.IsSelected(entity)) &&
                   (repoProtection == null || !repoProtection.IsEditDisabled(entity.MetaId, toField.Id, entity.Id));
        }
    }
}*/