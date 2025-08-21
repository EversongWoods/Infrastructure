/*
<copyright file="BGBindersTableField.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGBindersTableField : BGBindersTable<BGDBField>
    {
        public BGBindersTableField(BGDataBinderBatchGo binder) : base("Field binders", binder, () => binder.FieldBinders ?? new List<BGDBField>())
        {
        }


        protected override Type GetValueType(BGDBField binder) => binder.FieldType;

        protected override void ShowResult(BGDBField item, float totalWidth)
        {
            var itemValueToBind = item.ValueToBind;
            var text = itemValueToBind == null ? "[null]" : itemValueToBind.ToString();
            if (text.IndexOf('\n') != -1) GUILayout.TextArea(text, BGStyle.Editor_textArea, GUILayout.Width(totalWidth));
            else GUILayout.Label(text, BGStyle.Editor_textField, BGEditorUtility.GetOptions(totalWidth, BGEditorUtility.MinRowHeight));
        }

        protected override void AddColumnsInternal(float availableSpace)
        {
            var repo = BGRepo.I;

            var widthRatio = availableSpace / 3;

            //Meta
            columns.Add(new Column(widthRatio, "Meta", "Source meta (can be replaced with template)", (i, binder, options) =>
            {
                var myBinder = (BGDBField)binder;

                var meta = BGRepo.I[BGId.Parse(myBinder.MetaIdString)];
                var hasMeta = meta != null;
                if (!GUILayout.Button(hasMeta ? meta.Name : "[None]", hasMeta ? BGStyle.CellButtonLB : BGStyle.CellButtonInvalidLB, options)) return;
                if (BGEntityNavigation.OnNavigationButtonPressed(meta, BGEntityNavigation.EffectOrigin.Inspector)) return;

                var listView = new BGFBMetasList(meta);
                listView.OnSelect = newMeta =>
                {
                    Undo.RecordObject(batchBinder, "meta change");
                    myBinder.MetaIdString = newMeta?.Id.ToString();
                    myBinder.FieldIdString = null;
                    myBinder.EntityIdString = null;
                    listView.Close();

                    //assign $locale field as default
                    if (newMeta != null && BGLocalizationEditorUglyHacks.IsLocalizationSingleValue(newMeta))
                    {
                        myBinder.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;
                        var targetType = myBinder.TargetType;
                        if (targetType != null)
                        {
                            var tableType = BGLocalizationEditorUglyHacks.GetTableType(newMeta);
                            if (!BGUtil.IsAssignable(tableType, targetType)) ClearTargets(myBinder);
                        }
                    }


                    GUIUtility.ExitGUI();
                };
                BGPopup.Popup("Choose a meta", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
            }));

            //Field
            columns.Add(new Column(widthRatio, "Field", "Source field (can be replaced with template or graph)", (i, binder, options) =>
            {
                var myBinder = (BGDBField)binder;
                var targetGo = binder.TargetGameObject;
                var meta = myBinder.Meta;
                if (meta == null) GUILayout.Label("Choose meta", ErrorStyle, options);
                else
                {
                    var fieldPath = myBinder.BindSourceProvider.FieldPath;
                    var hasField = fieldPath != null;
                    if (!GUILayout.Button(
                        hasField ? new GUIContent(fieldPath.PathAsNames, fieldPath.PathAsNames) : new GUIContent("[None]"),
                        hasField ? BGStyle.CellButtonLB : BGStyle.CellButtonInvalidLB, options
                    )) return;

                    ShowFieldChooser(meta, fieldPath, myBinder);
                }
            }));

            //Entity
            columns.Add(new Column(widthRatio, "Entity", "Source entity (can be replaced with template)", (i, binder, options) =>
            {
                var myBinder = (BGDBField)binder;
                var meta = myBinder.Meta;
                if (meta == null)
                {
                    GUILayout.Label("Choose meta", ErrorStyle, options);
                    BGEntityDragNDrop.DragArea(GUILayoutUtility.GetLastRect(), entity =>
                    {
                        Undo.RecordObject(batchBinder, "entity change");
                        myBinder.MetaIdString = entity.MetaId.ToString();
                        myBinder.EntityIdString = entity.Id.ToString();
                        if (AutoAssignLocaleField(entity.Meta)) myBinder.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;
                        Refresh(myBinder);
                        GUIUtility.ExitGUI();
                    });
                }
                else
                {
                    var entity = myBinder.Entity;
                    if (BGEntityDragNDrop.Button(new BGEntityDragNDrop.BGButtonContext(entity == null ? "None" : BGEditorUtility.GetEntityName(entity), entity != null, newEntity =>
                    {
                        Undo.RecordObject(batchBinder, "entity change");
                        var metaChanged = meta.Id != newEntity.MetaId;
                        if (metaChanged)
                        {
                            myBinder.MetaIdString = newEntity.MetaId.ToString();
                            myBinder.FieldIdString = null;
                            if (AutoAssignLocaleField(newEntity.Meta, myBinder)) myBinder.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;
                        }

                        myBinder.EntityIdString = newEntity.Id.ToString();
                        Refresh(myBinder);
                    })
                    {
                        style = entity == null ? BGStyle.CellButtonInvalidLB : BGStyle.CellButtonLB,
                        options = options
                    }))
                    {
                        if (BGEntityNavigation.OnNavigationButtonPressed(entity, BGEntityNavigation.EffectOrigin.Inspector)) return;
                        BGMetaManagerA.GetManager(meta.GetType()).ChoseObject(meta, newEntity =>
                        {
                            Undo.RecordObject(batchBinder, "entity change");
                            myBinder.EntityIdString = newEntity.Id.ToString();
                            Refresh(myBinder);
                        });
                    }
                }
            }));
        }

        private EditorWindow fieldPopup;

        private void ShowFieldChooser(BGMetaEntity meta, BGDBField.FieldPath fieldPath, BGDBField myBinder)
        {
            if (BGEditorPrefs.ShowFBConvertable)
            {
                var table = new BGFBFieldsTable(meta, myBinder.TargetType, fieldPath, () => ShowConvertibleToggle(meta, fieldPath, myBinder));
                table.OnSelect = t =>
                {
                    Undo.RecordObject(batchBinder, "field change");
                    SetNewField(meta, myBinder, t == null ? null : t.field, t == null ? null : t.function);
                    myBinder.AssignFunction(t == null ? null : t.function);

                    table.Close();
                    Refresh(myBinder);
                    EditorApplication.RepaintHierarchyWindow();
                    GUIUtility.ExitGUI();
                };
                BGPopup.Popup("Choose a field", 600, BGEditorDataBinderFieldGo.DefaultListHeight, popup =>
                {
                    fieldPopup = popup;
                    table.Gui(popup);
                });
            }
            else
            {
                var listView = new BGFBFieldsList(meta, null, fieldPath)
                {
                    AdditionalGui = () => ShowConvertibleToggle(meta, fieldPath, myBinder)
                };
                listView.OnSelect = t =>
                {
                    Undo.RecordObject(batchBinder, "field change");
                    SetNewField(meta, myBinder, t, null);
                    myBinder.AssignFunction(null);

                    listView.Close();
                    Refresh(myBinder);
                    EditorApplication.RepaintHierarchyWindow();
                    GUIUtility.ExitGUI();
                };
                BGPopup.Popup("Choose a field", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup =>
                {
                    fieldPopup = popup;
                    listView.Gui(popup);
                });
            }
        }

        private void SetNewField(BGMetaEntity meta, BGDBField myBinder, BGDBField.FieldPath t, BGFBFuntion function)
        {
            var oldFieldType = myBinder.FieldType;
            myBinder.FieldIdString = t == null ? null : t.PathAsIds;

            var clearTargets = true;
            if (t != null)
            {
                var targetType = t.UseSpecial ? t.ValueProvider.GetValueType(meta) : t.TargetField.ValueType;
                if (oldFieldType != null && (targetType == oldFieldType || (function != null && function.ReturnType == oldFieldType))) clearTargets = false;
            }

            if (clearTargets) ClearTargets(myBinder);
        }

        private void ShowConvertibleToggle(BGMetaEntity meta, BGDBField.FieldPath fieldPath, BGDBField myBinder)
        {
            BGEditorUtility.Toggle(new GUIContent("Show convertible fields", "Include all fields, which can be converted to a target type." +
                                                                      "Currently only toString function is supported, which can be used to convert any value to string." +
                                                                      "Custom functions are also support, custom function should extend BGFBFuntion class"),
                BGEditorPrefs.ShowFBConvertable, b =>
                {
                    BGEditorPrefs.ShowFBConvertable = b;
                    if (fieldPopup != null) fieldPopup.Close();
                    ShowFieldChooser(meta, fieldPath, myBinder);
                });
        }

        private static bool AutoAssignLocaleField(BGMetaEntity meta, BGDBField binder = null)
        {
            var targetType = binder?.TargetType;
            if (targetType != null) return BGLocalizationEditorUglyHacks.IsAssignableFrom(targetType, meta);

            return BGLocalizationEditorUglyHacks.IsAssignableFrom(BGLocalizationEditorUglyHacks.GetTableType(meta), meta);
        }

        protected override void ClearAll(BGDBField item)
        {
            base.ClearAll(item);
            item.MetaIdString = null;
            item.FieldIdString = null;
            item.EntityIdString = null;
        }

        protected override BGDBField Add()
        {
            var field = new BGDBField();
            batchBinder.EnsureFieldBinders().Add(field);
            return field;
        }

        protected override void Delete(BGDBField binder) => batchBinder.FieldBinders.Remove(binder);

        private static void Refresh(BGDBField item)
        {
            EditorApplication.RepaintHierarchyWindow();
            if (!Application.isPlaying) return;
            // if (!item.LiveUpdate) return;
            if (item.Error != null) return;

            item.Bind();
            if (item.LiveUpdate) item.AddFieldsListeners(() => item.Bind());
        }
    }
}