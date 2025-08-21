/*
<copyright file="BGBatchCopyWindow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// copy field values 
    /// </summary>
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGBatchCopyWindow : EditorWindow
    {
        private BGEditorUtility.EditorFloatingEffect effect;
        private BGField fromField;
        private BGField toField;

        public static void OpenBatchCopyWindow()
        {
            var instance = CreateInstance<BGBatchCopyWindow>();
            instance.titleContent = new GUIContent("Batch copy");
            instance.Show();
        }

        private void OnGUI() => BGEditorUtility.WindowLayout("Batch copy", Gui);

        private void Gui()
        {
            BGEditorUtility.HelpBox("This utility copies field values from one field to another one", MessageType.Info);

            string error = null;
            var table = BGEntitySelection.RetrieveFromActiveTable(ref error, SelectionChanged);
            if (error == null) Gui(table);
            else ShowError(error);

            if (effect != null)
                if (!effect.Process())
                    effect = null;
        }

        private void OnDestroy()
        {
            string error = null;
            var table = BGEntitySelection.RetrieveFromActiveTable(ref error, SelectionChanged);
            if (table?.EntitySelection != null) table.EntitySelection.SelectionChanged -= SelectionChanged;
        }

        private void Gui(BGTableEntities table)
        {
            var tableEntitySelection = table?.EntitySelection;
            if (tableEntitySelection == null)
            {
                ShowError("Please reopen this window because the context was lost");
                return;
            }

            tableEntitySelection.SelectionChanged -= SelectionChanged;
            tableEntitySelection.SelectionChanged += SelectionChanged;

            BGMetaEntity meta;
            if (tableEntitySelection.Meta == null || tableEntitySelection.Meta.IsDeleted) meta = null;
            else meta = tableEntitySelection.Meta;

            if (meta == null)
            {
                fromField = toField = null;
                ShowError("Meta is not selected in BGDatabase window");
            }
            else
            {
                if (fromField != null && (fromField.MetaId != meta.Id || fromField.IsDeleted)) fromField = null;
                if (toField != null && (toField.MetaId != meta.Id || toField.IsDeleted)) toField = null;

                const int labelWidth = 140;
                var windowWidth = position.width;

                using (BGUsingEditor.LabelWidth(labelWidth))
                {
                    using (BGUsingEditor.DisableGUI(true)) EditorGUILayout.TextField("Meta", meta.Name, BGStyle.Editor_textField);

                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Source field", labelWidth);
                        if (GUILayout.Button(fromField == null ? "None" : fromField.Name, fromField == null ? BGStyle.ButtonError : BGStyle.Button))
                        {
                            var listView = new BGFBFieldsList(
                                meta,
                                fromField == null ? null : new BGDBField.FieldPath(fromField, null),
                                f => !(f is BGFieldNested) && !BGLocalizationEditorUglyHacks.ExcludedFromBatchUpdate(f));
                            listView.OnSelect = t =>
                            {
                                fromField = t == null ? null : t.TargetField;
                                if (toField != null && (fromField == null || !IsCompatible(fromField, toField))) toField = null;
                                listView.Close();
                            };
                            BGPopup.Popup("Choose a field", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                        }
                    });

                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Destination field", labelWidth);
                        if (fromField == null) OneLineError("Choose the source field");
                        else
                        {
                            if (GUILayout.Button(toField == null ? "None" : toField.Name, toField == null ? BGStyle.ButtonError : BGStyle.Button))
                            {
                                var listView = new BGFBFieldsList(
                                    meta,
                                    toField == null ? null : new BGDBField.FieldPath(toField, null),
                                    f => !(f is BGFieldNested) && !BGLocalizationEditorUglyHacks.ExcludedFromBatchUpdate(f) && IsCompatible(fromField, f)
                                         && string.IsNullOrEmpty(f.Addon) && (!f.System || f is BGFieldEntityName) && f != fromField
                                );
                                listView.OnSelect = t =>
                                {
                                    toField = t == null ? null : t.TargetField;
                                    listView.Close();
                                };
                                BGPopup.Popup("Choose a field", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                            }
                        }
                    });

                    GUILayout.FlexibleSpace();

                    BGEditorUtility.Horizontal(() =>
                    {
                        var valid = fromField != null && toField != null && IsCompatible(fromField, toField);
                        using (BGUsingEditor.DisableGUI(!valid || meta.CountEntities == 0))
                        {
                            if (BGEditorUtility.Button("Update all " + tableEntitySelection.Meta.CountEntities + " rows!"))
                                BGEditorUtility.Confirm("Are you sure you want to update all " + tableEntitySelection.Meta.CountEntities + " rows?", () => CopyValues(meta.EntitiesToList()));
                        }

                        var visible = table.Provider();
                        using (BGUsingEditor.DisableGUI(!valid || visible.Count == 0))
                        {
                            if (BGEditorUtility.Button("Update visible " + visible.Count + " rows!"))
                                BGEditorUtility.Confirm("Are you sure you want to update visible " + visible.Count + " rows?", () => CopyValues(visible));
                        }

                        using (BGUsingEditor.DisableGUI(!valid || tableEntitySelection.Count == 0))
                        {
                            if (BGEditorUtility.Button("Update selected " + tableEntitySelection.Count + " rows!")) CopyValues(tableEntitySelection.EntitiesToList());
                        }
                    });
                }
            }
        }

        private static bool IsCompatible(BGField fromField, BGField toField)
        {
            if (fromField == null || toField == null) return false;
            if (BGReplacementUtils.AreFieldTypesEqual(fromField, toField)) return fromField.ConfigToString() == toField.ConfigToString();

            if (fromField is BGFieldEntityNameContract && (toField is BGFieldStringContract || toField is BGFieldTextContract)) return true;
            if (fromField is BGFieldStringContract && toField is BGFieldEntityNameContract) return true;

            return false;
        }

        private void CopyValues(List<BGEntity> entities)
        {
            if (entities == null || entities.Count == 0) return;
            effect = new BGEditorUtility.EditorFloatingEffect(this, "Values copied!");
            effect.Start(Event.current.mousePosition - new Vector2(0, 21));


            var repoProtection = BGAddonManagerModding.RepoProtection;
            var request = new BGCopyCellRequest
            {
                FromField = fromField,
            };
            entities.ForEach(entity =>
            {
                if (repoProtection != null && repoProtection.IsEditDisabled(entity.MetaId, toField.Id, entity.Id)) return;
                request.FromEntityIndex = entity.Index;
                request.ToEntityIndex = entity.Index;
                toField.CopyValue(request);
            });
            BGEditorUtility.FireAnyChangeAndMarkDirtyKeysAndIndexes(toField.Meta.Repo);
        }

        private void SelectionChanged() => Repaint();

        private void OneLineError(string message) => GUILayout.Label(message, BGStyle.Attention);

        private void ShowError(string message) => BGEditorUtility.HelpBox(message, MessageType.Error);
    }
}