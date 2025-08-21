/*
<copyright file="BGBatchUpdateWindow.cs" company="Origine">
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
    /// Change field values for multiple selected rows
    /// </summary>
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGBatchUpdateWindow : EditorWindow
    {
        private BGEditorUtility.EditorFloatingEffect effect;
        private BGFieldManagerA fieldManager;
        private BGField fieldDelegate;
        private BGField field;

        public static void OpenBatchUpdateWindow()
        {
            var instance = CreateInstance<BGBatchUpdateWindow>();
            instance.field = null;
            instance.fieldDelegate = null;
            instance.titleContent = new GUIContent("Batch update");
            instance.Show();
        }

        private void OnGUI() => BGEditorUtility.WindowLayout("Batch update", Gui);

        private void Gui()
        {
            BGEditorUtility.HelpBox("This utility set field values for multiple (selected/visible/all) rows at once", MessageType.Info);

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
                ShowError("Please reopen this window, because the context was lost");
                return;
            }

            tableEntitySelection.SelectionChanged -= SelectionChanged;
            tableEntitySelection.SelectionChanged += SelectionChanged;

            BGMetaEntity meta;
            if (tableEntitySelection.Meta == null || tableEntitySelection.Meta.IsDeleted) meta = null;
            else meta = tableEntitySelection.Meta;

            if (meta == null)
            {
                field = fieldDelegate = null;
                fieldManager = null;
                ShowError("Meta is not selected in BGDatabase window");
            }
            else
            {
                if (field != null && field.MetaId != meta.Id)
                {
                    field = fieldDelegate = null;
                    fieldManager = null;
                }

                const int labelWidth = 140;
                var windowWidth = position.width;

                using (BGUsingEditor.LabelWidth(labelWidth))
                {
                    using (BGUsingEditor.DisableGUI(true)) EditorGUILayout.TextField("Meta", meta.Name, BGStyle.Editor_textField);

                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("The field to update", labelWidth);
                        if (GUILayout.Button(field == null ? "None" : field.Name, field == null ? BGStyle.ButtonError : BGStyle.Button))
                        {
                            var listView = new BGFBFieldsList(
                                meta,
                                field == null ? null : new BGDBField.FieldPath(field, null),
                                f => !(f is BGFieldNested) && !BGLocalizationEditorUglyHacks.ExcludedFromBatchUpdate(f));
                            listView.OnSelect = t =>
                            {
                                field = t == null ? null : t.TargetField;
                                FieldChanged();
                                listView.Close();
                            };
                            BGPopup.Popup("Choose a field", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                        }
                    });


                    var valid = field != null && fieldManager != null;
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("The value to set", labelWidth);
                        if (!valid) OneLineError("Choose the field");
                        else
                        {
                            var fieldEditorWidth = Mathf.Max(100, windowWidth - labelWidth - 20);
                            fieldManager.Edit(new BGEntityViewContext(BGEntityViewContext.ModeEnum.Editor, null),
                                fieldDelegate, fieldDelegate.Meta.GetEntity(0), new BGFieldViewContext(fieldEditorWidth, BGEditorUtility.MinRowHeight, 0, 1));
                        }
                    });

                    GUILayout.FlexibleSpace();

                    BGEditorUtility.Horizontal(() =>
                    {
                        using (BGUsingEditor.DisableGUI(!valid || meta.CountEntities == 0))
                        {
                            if (BGEditorUtility.Button("Update all " + tableEntitySelection.Meta.CountEntities + " rows!"))
                                BGEditorUtility.Confirm("Are you sure you want to update all " + tableEntitySelection.Meta.CountEntities + " rows?", () => UpdateRows(meta.EntitiesToList()));
                        }
                        
                        var filtered = table.FilteredEntitiesWithoutPager;
                        using (BGUsingEditor.DisableGUI(!valid || filtered.Count == 0))
                        {
                            if (BGEditorUtility.Button("Update filtered " + filtered.Count + " rows!"))
                                BGEditorUtility.Confirm("Are you sure you want to update filtered " + filtered.Count + " rows?", () => UpdateRows(filtered));
                        }
                        

                        var visible = table.Provider();
                        using (BGUsingEditor.DisableGUI(!valid || visible.Count == 0))
                        {
                            if (BGEditorUtility.Button("Update visible " + visible.Count + " rows!"))
                                BGEditorUtility.Confirm("Are you sure you want to update visible " + visible.Count + " rows?", () => UpdateRows(visible));
                        }

                        using (BGUsingEditor.DisableGUI(!valid || tableEntitySelection.Count == 0))
                        {
                            if (BGEditorUtility.Button("Update selected " + tableEntitySelection.Count + " rows!")) UpdateRows(tableEntitySelection.EntitiesToList());
                        }
                    });
                }
            }
        }

        private void UpdateRows(List<BGEntity> entities)
        {
            if (entities == null || entities.Count == 0) return;
            effect = new BGEditorUtility.EditorFloatingEffect(this, "Rows updated!");
            effect.Start(Event.current.mousePosition - new Vector2(0, 21));


            var repoProtection = BGAddonManagerModding.RepoProtection;
            var request = new BGCopyCellRequest
            {
                FromField = fieldDelegate,
                FromEntityIndex = 0,
            };
            entities.ForEach(entity =>
            {
                if (repoProtection != null && repoProtection.IsEditDisabled(entity.MetaId, field.Id, entity.Id)) return;

                // field.CopyValue(fieldDelegate, fieldDelegate.Meta.GetEntity(0).Id, 0, entity.Id);
                request.ToEntityIndex = entity.Index;
                field.CopyValue(request);
            });
            BGEditorUtility.FireAnyChangeAndMarkDirtyKeysAndIndexes(field.Meta.Repo);
        }

        private void SelectionChanged() => Repaint();

        private void OneLineError(string message) => GUILayout.Label(message, BGStyle.Attention);

        private void FieldChanged()
        {
            if (field == null) fieldManager = null;
            else
            {
                var repo = new BGRepo();
                var metaDelegate = new BGMetaRow(repo, field.Meta.Name);
                metaDelegate.NewEntity();
                fieldDelegate = field is BGFieldEntityName ? metaDelegate.NameField : field.CloneTo(metaDelegate, false);
                switch (field)
                {
                    case BGRelationI relation:
                        relation.RelatedMeta.CloneTo(repo, null, f => f is BGFieldEntityName, true);
                        break;
                    case BGManyTablesRelationI manyRelation:
                    {
                        var relatedMetas = manyRelation.RelatedMetas;
                        foreach (var relatedMeta in relatedMetas) relatedMeta.CloneTo(repo, null, f => f is BGFieldEntityName, true);

                        break;
                    }
                }

                fieldManager = BGFieldManagerA.GetManager(fieldDelegate.GetType(), true);
            }
        }

        private void ShowError(string message) => BGEditorUtility.HelpBox(message, MessageType.Error);
    }
}