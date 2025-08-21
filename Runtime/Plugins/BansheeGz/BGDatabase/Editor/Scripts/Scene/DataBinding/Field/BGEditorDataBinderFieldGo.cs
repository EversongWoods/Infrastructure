/*
<copyright file="BGEditorDataBinderFieldGo.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGDataBinderFieldGo))]
    public class BGEditorDataBinderFieldGo : BGEditorDataBinderSingleGoA<BGDBField>
    {
        public const int DefaultListHeight = 500;
        private BGDataBinderFieldGo dataBinderFieldGo;

        protected override Type TargetType => dataBinderFieldGo.TargetType;
        private BGMetaEntity Meta => dataBinderFieldGo.Meta;

        public static List<Type> Types
        {
            get
            {
                var typesSet = new HashSet<Type>();
                var repo = BGRepo.I;
                repo.ForEachMeta(m =>
                {
                    m.ForEachField(field =>
                    {
                        var valueType = field.ValueType;
//                    if (valueType.IsGenericType && valueType.GetGenericTypeDefinition() == typeof(List<>)) return;
                        typesSet.Add(valueType);
                    });
                });
                var types = typesSet.ToList();
                // types.Insert(0, null);
                return types;
            }
        }

        protected override void OnEnableInternal()
        {
            base.OnEnableInternal();
            dataBinderFieldGo = (BGDataBinderFieldGo)target;
        }

        protected override void InspectorResult()
        {
            var error = dataBinderFieldGo.Error;
            if (error != null) BGEditorUtility.HelpBox(error, MessageType.Error);
            else
            {
                if (dataBinderFieldGo.IsUsingSpecialField)
                    using (BGUsingEditor.DisableGUI(true))
                    {
                        var valueToBind = dataBinderFieldGo.ValueToBind;
                        GUILayout.TextArea(valueToBind == null ? "[null]" : valueToBind.ToString(), BGStyle.Editor_textArea);
                    }
                else
                {
                    var field = dataBinderFieldGo.Field;
                    var entity = dataBinderFieldGo.Entity;
                    var path = dataBinderFieldGo.FieldPath;
                    if (path != null && field != null)
                    {
                        var targetEntity = path.GetTargetEntity(entity);
                        if (targetEntity == null) BGEditorUtility.HelpBox("Target entity does not exist", MessageType.Error);
                        else
                        {
                            var context = new BGEntityViewContext(BGEntityViewContext.ModeEnum.Editor, null);
                            var fieldContext = new BGFieldViewContext((int)(EditorGUIUtility.currentViewWidth - EditorGUIUtility.labelWidth) - 54, 21, 0, 1);
                            BGEditorUtility.Horizontal(() =>
                            {
                                EditorGUILayout.LabelField(field.Name, GUILayout.Width(EditorGUIUtility.labelWidth));
                                BGFieldManagerA.GetManager(field.GetType()).Edit(context, field, targetEntity, fieldContext);
                            });
                        }
                    }
                }
            }
        }

        protected override void InspectorSource()
        {
            if (BGRepo.I.CountMeta == 0) BGEditorUtility.HelpBox("There is no meta in your database", MessageType.Info);
            else
            {
                //------------------------- Meta
                BGEditorUtility.WithLabel("Meta", () =>
                {
                    var meta = dataBinderFieldGo.Meta;
                    var hasMeta = meta != null;
                    if (!GUILayout.Button(hasMeta ? meta.Name : "[None]", hasMeta ? BGStyle.Button : BGStyle.ButtonError)) return;

                    if (BGEntityNavigation.OnNavigationButtonPressed(meta, BGEntityNavigation.EffectOrigin.Inspector)) return;

                    var listView = new BGFBMetasList(meta);
                    listView.OnSelect = newMeta =>
                    {
                        Undo.RecordObject(dataBinderFieldGo, "meta change");
                        dataBinderFieldGo.Entity = null;
                        dataBinderFieldGo.Field = null;
                        dataBinderFieldGo.Meta = newMeta;
                        listView.Close();

                        //assign $locale field as default
                        if (newMeta != null && IsAssignableLocaleMeta(newMeta)) dataBinderFieldGo.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;

                        GUIUtility.ExitGUI();
                    };
                    BGPopup.Popup("Choose a meta", 400, DefaultListHeight, popup => listView.Gui(popup));
                });

                //------------------------- Field
                if (dataBinderFieldGo.TargetType == null) EditorGUILayout.LabelField("Field", "Select target type first", BGStyle.RedText);
                else if (dataBinderFieldGo.Meta == null) EditorGUILayout.LabelField("Field", "Select meta first", BGStyle.RedText);
                // else if (fieldList.Count < 2) EditorGUILayout.LabelField("Field", "No field with specified type", BGStyle.RedText);
                else
                {
                    BGEditorUtility.WithLabel("Field", () =>
                    {
                        var fieldPath = dataBinderFieldGo.FieldPath;
                        var hasField = fieldPath != null;
                        if (!GUILayout.Button(hasField ? fieldPath.PathAsNames : "[None]", hasField ? BGStyle.Button : BGStyle.ButtonError)) return;

                        ShowFieldChooser();
                    });
                }

                //------------------------- Entity
                if (dataBinderFieldGo.Meta == null)
                {
                    //no meta
                    BGEditorUtility.Horizontal(() =>
                    {
                        EditorGUILayout.LabelField(
                            new GUIContent("Entity", "Click or drag to choose. You can drag ID value from main database window to this parameter to select an entity"),
                            new GUIContent("<color=red>Select meta first</color> (OR DRAG HERE)", "Click and drag the button under ID column of main window here to assign entity"),
                            new GUIStyle(BGStyle.Editor_label) { richText = true }
                        );

                        BGEntityDragNDrop.DragArea(GUILayoutUtility.GetLastRect(), newEntity =>
                        {
                            Undo.RecordObject(dataBinderFieldGo, "entity change");
                            dataBinderFieldGo.Meta = newEntity.Meta;
                            dataBinderFieldGo.Entity = newEntity;
                            if (IsAssignableLocaleMeta(newEntity.Meta))
                            {
                                dataBinderFieldGo.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;
                                dataBinderFieldGo.FunctionCode = 0;
                                dataBinderFieldGo.FunctionClass = null;
                            }
                            BindIfRuntime(dataBinderFieldGo);
                            EditorApplication.RepaintHierarchyWindow();
                        });
                    });
                }
                else
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        var label = "None";
                        var entityId = BGId.Parse(dataBinderFieldGo.EntityIdString);
                        BGEntity entity = null;
                        if (!entityId.IsEmpty)
                        {
                            entity = Meta.GetEntity(entityId);
                            if (entity != null) label = BGEditorUtility.GetEntityName(entity);
                        }


                        BGEditorUtility.Label("Entity", (int)EditorGUIUtility.labelWidth);
                        if (BGEntityDragNDrop.Button(new BGEntityDragNDrop.BGButtonContext(label, entity != null, newEntity =>
                        {
                            Undo.RecordObject(dataBinderFieldGo, "entity change");
                            var metaChanged = !Equals(dataBinderFieldGo.Meta, newEntity?.Meta);
                            if (metaChanged)
                            {
                                dataBinderFieldGo.Meta = newEntity?.Meta;
                                dataBinderFieldGo.Field = null;
                                if (dataBinderFieldGo.Meta != null && IsAssignableLocaleMeta(dataBinderFieldGo.Meta))
                                {
                                    dataBinderFieldGo.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;
                                    dataBinderFieldGo.FunctionCode = 0;
                                    dataBinderFieldGo.FunctionClass = null;
                                }
                            }

                            dataBinderFieldGo.Entity = newEntity;
                            EditorApplication.RepaintHierarchyWindow();

                            GUIUtility.ExitGUI();
                        })))
                        {
                            if (BGEntityNavigation.OnNavigationButtonPressed(entity, BGEntityNavigation.EffectOrigin.Inspector)) return;
                            BGMetaManagerA.GetManager(Meta.GetType()).ChoseObject(Meta, newEntity =>
                            {
                                Undo.RecordObject(dataBinderFieldGo, "entity change");
                                dataBinderFieldGo.Entity = newEntity;
                                BindIfRuntime(dataBinderFieldGo);
                                EditorApplication.RepaintHierarchyWindow();
                                GUIUtility.ExitGUI();
                            });
                        }
                    });
                }


                //Live update
                /*if (dataBinderFieldGo.IsUsingSpecialField) BGEditorUtility.Label("LiveUpdate is not supported for localized data");
                else*/
                if (dataBinderFieldGo.Field is BGFieldCalcI) BGEditorUtility.Label("LiveUpdate is not supported for calc field yet");
                // else if (dataBinderFieldGo.Field is BGFieldCodedI) BGEditorUtility.Label("LiveUpdate is not supported for programmable field yet");
                else
                {
                    using (BGUsingEditor.DisableGUI(Application.isPlaying))
                    {
                        BGEditorUtility.EditorToggle("Live Update", dataBinderFieldGo.LiveUpdate, value =>
                        {
                            Undo.RecordObject(dataBinderFieldGo, "liveUpdate change");
                            dataBinderFieldGo.LiveUpdate = value;
                        });
                    }
                }

                BGEntityNavigation.ProcessEffect(BGEntityNavigation.EffectOrigin.Inspector);
            }
        }

        private EditorWindow fieldPopup;

        private void ShowFieldChooser()
        {
            if (BGEditorPrefs.ShowFBConvertable)
            {
                var table = new BGFBFieldsTable(dataBinderFieldGo.Meta, dataBinderFieldGo.TargetType, dataBinderFieldGo.FieldPath, ShowConvertibleToggle);
                table.OnSelect = t =>
                {
                    Undo.RecordObject(dataBinderFieldGo, "field change");
                    dataBinderFieldGo.FieldIdString = t == null ? null : t.field.PathAsIds;
                    dataBinderFieldGo.AssignFunction(t == null ? null : t.function);
                    table.Close();
                    BindIfRuntime(dataBinderFieldGo);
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
                var listView = new BGFBFieldsList(dataBinderFieldGo.Meta, dataBinderFieldGo.TargetType, dataBinderFieldGo.FieldPath)
                {
                    AdditionalGui = ShowConvertibleToggle
                };
                listView.OnSelect = t =>
                {
                    Undo.RecordObject(dataBinderFieldGo, "field change");
                    dataBinderFieldGo.FieldIdString = t == null ? null : t.PathAsIds;
                    dataBinderFieldGo.AssignFunction(null);
                    listView.Close();
                    BindIfRuntime(dataBinderFieldGo);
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

        private void ShowConvertibleToggle()
        {
            BGEditorUtility.Toggle(new GUIContent("Show convertible fields", "Include all fields, which can be converted to a target type." +
                                                                      "Currently only toString function is supported, which can be used to convert any value to string"+
                                                                      "Custom functions are also support, custom function should extend BGFBFuntion class"),
                BGEditorPrefs.ShowFBConvertable, b =>
                {
                    BGEditorPrefs.ShowFBConvertable = b;
                    if (fieldPopup != null) fieldPopup.Close();
                    ShowFieldChooser();
                });
        }

        protected override void InspectorTarget()
        {
            //------------------------- Type
            BGEditorUtility.WithLabel("Type", () =>
            {
                var typeString = dataBinderFieldGo.TargetTypeString;
                var hasTypeString = !string.IsNullOrEmpty(typeString);
                if (!GUILayout.Button(hasTypeString ? typeString : "[None]", hasTypeString ? BGStyle.Button : BGStyle.ButtonError)) return;
                var listView = new BGFBTypesList(Types, dataBinderFieldGo.TargetType);
                listView.OnSelect = t =>
                {
                    Undo.RecordObject(dataBinderFieldGo, "type change");
                    dataBinderFieldGo.TargetType = t;
                    dataBinderFieldGo.Field = null;

                    ClearTarget();
                    listView.Close();
                    GUIUtility.ExitGUI();
                };
                BGPopup.Popup("Choose a type", 400, DefaultListHeight, popup => listView.Gui(popup));
            });
        }

        internal bool IsAssignableLocaleMeta(BGMetaEntity meta) => BGLocalizationEditorUglyHacks.IsAssignableFrom(TargetType, meta);

        public static void FillFields(BGMetaEntity meta, Type targetType, List<BGDBField.FieldPath> fieldList) => GatherFields(meta, targetType, fieldList, 0, new List<BGFieldRelationSingleContract>());

        private static void GatherFields(BGMetaEntity meta, Type targetType, List<BGDBField.FieldPath> fieldList, int level, List<BGFieldRelationSingleContract> basePath)
        {
            if (level >= 3) return;
            meta.ForEachField(field =>
            {
                if (targetType == null || IsAssignableFrom(targetType, field)) fieldList.Add(new BGDBField.FieldPath(field, basePath));
                if (field is BGFieldRelationSingleContract relationSingle
                )
                {
                    GatherFields(relationSingle.To, targetType, fieldList, level + 1, new List<BGFieldRelationSingleContract>(basePath) { relationSingle });
                }
            }, field => targetType == null || IsAssignableFrom(targetType, field) || field is BGFieldRelationSingleContract);

            BGLocalizationEditorUglyHacks.DataBinderFillSpecialFields(meta, basePath, fieldList);
        }

        private static bool IsAssignableFrom(Type targetType, BGField field) => field.ValueType.IsAssignableFrom(targetType);


    }
}