/*
<copyright file="BGToolCopyFieldValues.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGToolCopyFieldValues : BGEntityTool
    {
        private int fromFieldIndex;
        private string fromFieldName;

        private int toFieldIndex;
        private string toFieldName;
        private bool selectedRowsOnly;
        private BGModdingRepoProtection repoProtection;
        private BGField toField;


        public override string Title => "Copy field values";

        public override string Description => "This utility copy all values from a field to another field. Both fields should have the same value type";

        protected override Vector2 Size => new Vector2(400, 300);

        public override void Ui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                selectedRowsOnly = EditorGUILayout.Toggle("Selected rows only", selectedRowsOnly, BGStyle.Editor_Toggle);
                GUILayout.Label("(" + Selection.Count + ") selected", BGStyle.Editor_label);
            });
            //--------------------------  from field
            var meta = Meta;

            var fromFieldList = new List<string> { "No field" };
            meta.ForEachField(field => fromFieldList.Add(field.Name), field =>
            {
                if (field.ReadOnly) return field is BGStorable<string>;
                return true;
            });

            BGEditorUtility.Popup("From field", fromFieldIndex, fromFieldList.ToArray(), newVal =>
            {
                fromFieldIndex = newVal;
                fromFieldName = fromFieldIndex == 0 ? null : fromFieldList[fromFieldIndex];

                toFieldIndex = 0;
                toFieldName = null;
            });

            //--------------------------  to field
            if (fromFieldIndex == 0)
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("To field");
                    BGEditorUtility.Label("Please, choose 'from field' first");
                });
            else
            {
                var fromField = meta.GetField(fromFieldName, false);
                if (fromField != null)
                {
                    var toFieldList = new List<string> { "No field" };
                    meta.ForEachField(field => toFieldList.Add(field.Name), field =>
                    {
                        if (field.ValueType != fromField.ValueType) return false;
                        if (field.Id == fromField.Id) return false;
                        if (field.ReadOnly) return field is BGStorable<string>;
                        if (field is BGFieldNested || BGLocalizationEditorUglyHacks.ExcludedFromBatchUpdate(field)) return false;
                        if (field is BGAbstractRelationI) return false;
                        return true;
                    });
                    BGEditorUtility.Popup("To field", toFieldIndex, toFieldList.ToArray(), newVal =>
                    {
                        toFieldIndex = newVal;
                        toFieldName = toFieldIndex == 0 ? null : toFieldList[toFieldIndex];
                    });
                }
            }
        }

        public override void DoIt()
        {
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(fromFieldName), "Please, choose 'from field'");
            BGEditorUtility.ExitIf(!Meta.HasField(fromFieldName), "Please, choose 'from field'");

            BGEditorUtility.ExitIf(string.IsNullOrEmpty(toFieldName), "Please, choose 'to field'");
            BGEditorUtility.ExitIf(!Meta.HasField(toFieldName), "Please, choose 'to field'");
            BGEditorUtility.ExitIf(selectedRowsOnly && Selection.Count == 0, "No rows selected");

            var fromField = Meta.GetField(fromFieldName);
            toField = Meta.GetField(toFieldName);

            repoProtection = BGAddonManagerModding.RepoProtection;
            if (fromField.GetType() == toField.GetType())
            {
                Meta.ForEachEntity(entity => toField.CopyValue(fromField, entity.Id, entity.Index, entity.Id), FilterEntity);
                Meta.Repo.Events.FireAnyChange();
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
                    Meta.Repo.Events.FireAnyChange();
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
}