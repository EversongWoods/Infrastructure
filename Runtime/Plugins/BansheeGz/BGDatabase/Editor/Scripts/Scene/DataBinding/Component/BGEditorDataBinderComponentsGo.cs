/*
<copyright file="BGEditorDataBinderComponentsGo.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGDataBinderComponentsGo))]
    public class BGEditorDataBinderComponentsGo : BGEditorDataBinderGoA
    {
        private BGDataBinderComponentsGo Binder=>(BGDataBinderComponentsGo)dataBinderGo;
        private BGButtonGroup sourceButtonGroup;

        public static readonly BGCalcTypeCode[] TypeOptions =
        {
            BGCalcTypeCodeRegistry.String,
            BGCalcTypeCodeRegistry.Bool,
            BGCalcTypeCodeRegistry.Int,
            BGCalcTypeCodeRegistry.Float,
            BGCalcTypeCodeRegistry.Object,
            BGCalcTypeCodeRegistry.Long,
        };

        protected override void OnEnableInternal()
        {
            
        }

        protected override void OnDisable()
        {
            sourceButtonGroup = null;
            var graph = Binder.Graph;
            if (graph != null) graph.OnAnyChange -= SaveGraph;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            BGEditorUtility.UniformStyle(() =>
            {
                BGEditorUtility.TabPanel("Target", () =>
                {
                    BGEditorUtility.TextField("Component class", Binder.TargetComponentClassName, v =>
                    {
                        Undo.RecordObject(Binder, "Component class change");
                        Binder.TargetComponentClassName = v;
                    });
                    if (Binder.TargetComponentType == null)
                        EditorGUILayout.LabelField("Field",
                            string.IsNullOrEmpty(Binder.TargetComponentClassName) ? "Select component class first" : "Component class can not be found",
                            BGStyle.RedText);
                    else
                    {
                        BGEditorUtility.WithLabel("Field/Property", () =>
                        {
                            var fieldName = Binder.TargetFieldName;
                            var noValue = Binder.TargetField == null;
                            if (!GUILayout.Button(noValue ? new GUIContent(fieldName ?? "[None]") : new GUIContent(fieldName, fieldName),
                                noValue ? BGStyle.CellButtonInvalid : BGStyle.Button)) return;

                            var myTargets = new Targets(Binder.TargetComponentType);
                            myTargets.ShowAsDropDownMenu(option =>
                            {
                                Undo.RecordObject(Binder, "target change");
                                if (option == null) Binder.TargetFieldName = null;
                                else Binder.TargetFieldName = option.Name;
                            });
                        });
                    }

                    BGEditorUtility.TextField("Include tag", Binder.IncludeTag, v =>
                    {
                        Undo.RecordObject(Binder, "Include tag change");
                        Binder.IncludeTag = v;
                    });
                    BGEditorUtility.TextField("Exclude tag", Binder.ExcludeTag, v =>
                    {
                        Undo.RecordObject(Binder, "Exclude tag change");
                        Binder.ExcludeTag = v;
                    });
                });

                //            GUILayout.Space(4);
                BGEditorUtility.TabPanel("Source", () =>
                {
                    //------------------------- method
                    SourceMethod();
                    if (sourceButtonGroup == null)
                    {
                        sourceButtonGroup = new BGButtonGroup(new GUIContent("Source type"), 90,
                            new[]
                            {
                                new GUIContent("Field", "Cell value"),
                                new GUIContent("Template", "Template value"),
                                new GUIContent("Graph", "Graph value")
                            },
                            new int[] { 70, 70, 70 }, () =>
                            {
                                Undo.RecordObject(Binder, "Source type change");
                                Binder.SourceType = (BGDataBinderComponentsGo.DataBinderComponentsSourceType)sourceButtonGroup.Current;
                            });
                    }

                    sourceButtonGroup.Current = (int)Binder.SourceType;

                    sourceButtonGroup.Gui();

                    switch (Binder.SourceType)
                    {
                        case BGDataBinderComponentsGo.DataBinderComponentsSourceType.Field:
                            FieldGui();
                            break;
                        case BGDataBinderComponentsGo.DataBinderComponentsSourceType.Template:
                            TemplateGui();
                            break;
                        case BGDataBinderComponentsGo.DataBinderComponentsSourceType.Graph:
                            GraphGui();
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(Binder.SourceType));
                    }

                    using (BGUsingEditor.DisableGUI(Application.isPlaying))
                    {
                        BGEditorUtility.EditorToggle("Live Update", Binder.LiveUpdate, value =>
                        {
                            Undo.RecordObject(Binder, "liveUpdate change");
                            Binder.LiveUpdate = value;
                        });
                    }
                });

                //------------------------- Result
                /*
                BGEditorUtility.TabPanel("Result", () =>
                {
                    var error = binder.Error;
                    if (error != null) BGEditorUtility.HelpBox(error, MessageType.Error);
                    else
                    {
                        InspectorResult();
                        BindButtons();
                    }
                });
                */


                IgnoreErrors();
            });
        }

        private void FieldGui()
        {
            if (BGRepo.I.CountMeta == 0) BGEditorUtility.HelpBox("There is no meta in your database", MessageType.Info);
            else
            {
                //------------------------- Meta
                BGEditorUtility.WithLabel("Meta", () =>
                {
                    var meta = Binder.Meta;
                    var hasMeta = meta != null;
                    if (!GUILayout.Button(hasMeta ? meta.Name : "[None]", hasMeta ? BGStyle.Button : BGStyle.ButtonError)) return;

                    if (BGEntityNavigation.OnNavigationButtonPressed(meta, BGEntityNavigation.EffectOrigin.Inspector)) return;

                    var listView = new BGFBMetasList(meta);
                    listView.OnSelect = newMeta =>
                    {
                        Undo.RecordObject(Binder, "meta change");
                        Binder.Entity = null;
                        Binder.Field = null;
                        Binder.Meta = newMeta;
                        listView.Close();

                        //assign $locale field as default
                        if (newMeta != null && BGLocalizationEditorUglyHacks.IsLocalizationSingleValue(newMeta)) Binder.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;

                        GUIUtility.ExitGUI();
                    };
                    BGPopup.Popup("Choose a meta", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                });

                //------------------------- Field
                if (Binder.Meta == null) EditorGUILayout.LabelField("Field", "Select meta first", BGStyle.RedText);
                else
                {
                    BGEditorUtility.WithLabel("Field", () =>
                    {
                        var fieldPath = Binder.FieldPath;
                        var hasField = fieldPath != null;
                        if (!GUILayout.Button(hasField ? fieldPath.PathAsNames : "[None]", hasField ? BGStyle.Button : BGStyle.ButtonError)) return;

                        var listView = new BGFBFieldsList(Binder.Meta, null, fieldPath);
                        listView.OnSelect = t =>
                        {
                            Undo.RecordObject(Binder, "field change");
                            Binder.FieldIdString = t == null ? null : t.PathAsIds;
                            listView.Close();
                            GUIUtility.ExitGUI();
                        };
                        BGPopup.Popup("Choose a field", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                    });
                }

                //------------------------- Entity
                if (Binder.Meta == null)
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
                            Undo.RecordObject(Binder, "entity change");
                            Binder.Meta = newEntity.Meta;
                            Binder.Entity = newEntity;
                            if (BGLocalizationEditorUglyHacks.IsLocalizationSingleValue(newEntity.Meta)) Binder.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;
                        });
                    });
                }
                else
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        var label = "None";
                        var entityId = BGId.Parse(Binder.EntityIdString);
                        BGEntity entity = null;
                        if (!entityId.IsEmpty)
                        {
                            entity = Binder.Meta.GetEntity(entityId);
                            if (entity != null) label = BGEditorUtility.GetEntityName(entity);
                        }


                        BGEditorUtility.Label("Entity", (int)EditorGUIUtility.labelWidth);
                        if (BGEntityDragNDrop.Button(new BGEntityDragNDrop.BGButtonContext(label, entity != null, newEntity =>
                        {
                            Undo.RecordObject(Binder, "entity change");
                            var metaChanged = !Equals(Binder.Meta, newEntity?.Meta);
                            if (metaChanged)
                            {
                                Binder.Meta = newEntity?.Meta;
                                Binder.Field = null;
                                if (Binder.Meta != null && BGLocalizationEditorUglyHacks.IsLocalizationSingleValue(Binder.Meta)) Binder.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;
                            }

                            Binder.Entity = newEntity;

                            GUIUtility.ExitGUI();
                        })))
                        {
                            if (BGEntityNavigation.OnNavigationButtonPressed(entity, BGEntityNavigation.EffectOrigin.Inspector)) return;
                            BGMetaManagerA.GetManager(Binder.Meta.GetType()).ChoseObject(Binder.Meta, newEntity =>
                            {
                                Undo.RecordObject(Binder, "entity change");
                                Binder.Entity = newEntity;
                                GUIUtility.ExitGUI();
                            });
                        }
                    });
                }
            }
        }

        private void GraphGui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.Label("Graph result type", BGStyle.Editor_label, GUILayout.Width(EditorGUIUtility.labelWidth));
                var index = 4;
                switch (Binder.GraphTypeCode)
                {
                    case BGCalcTypeCodeString.Code:
                        index = 0;
                        break;
                    case BGCalcTypeCodeBool.Code:
                        index = 1;
                        break;
                    case BGCalcTypeCodeInt.Code:
                        index = 2;
                        break;
                    case BGCalcTypeCodeFloat.Code:
                        index = 3;
                        break;
                    case BGCalcTypeCodeLong.Code:
                        index = 5;
                        break;
                }

                var newIndex = EditorGUILayout.Popup(index, Array.ConvertAll(TypeOptions, t => t.Name).ToArray(), BGStyle.Editor_MiniPopup);
                if (index != newIndex)
                {
                    var graph = Binder.Graph;
                    if (graph != null)
                    {
                        if (!BGEditorDataBinderGraphGo.ConfirmSetResultRemoval(graph, Binder)) return;

                        Undo.RecordObject(Binder, "type change");
                        Binder.GraphTypeCode = TypeOptions[newIndex].TypeCode;
                    }
                }
            });
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.Label("Graph", BGStyle.Editor_label, GUILayout.Width(EditorGUIUtility.labelWidth));
                if (!GUILayout.Button("Edit", BGStyle.Button)) return;

                var graph = Binder.Graph;
                if (graph != null)
                {
                    graph.OnAnyChange -= SaveGraph;
                    graph.OnAnyChange += SaveGraph;
                }

                BGCalcWindow.OpenWindow(new BGCalcGraphViewContext(() => Binder.Graph,
                    BGCalcTypeCodeRegistry.Get(Binder.GraphTypeCode),
                    BGCalcGraphTypeEnum.GraphBinder)
                );
            });
        }

        private void SaveGraph()
        {
            if (Binder == null) return;
            Undo.RecordObject(Binder, "Before changing graph");
            Binder.GraphContent = Binder.Graph.ToBytes();
        }


        private void TemplateGui()
        {
            var newTemplate = EditorGUILayout.TextArea(Binder.Template, BGStyle.Editor_textArea, GUILayout.MinHeight(44));
            if (newTemplate != Binder.Template)
            {
                Undo.RecordObject(Binder, "template change");
                Binder.Template = newTemplate;
                if (Binder.LiveUpdate && EditorApplication.isPlaying) Binder.Bind();

                GUIUtility.ExitGUI();
            }
        }

        internal class Targets
        {
            private readonly List<Option> options = new List<Option>();

            public Targets(Type type)
            {
                var bindingFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
                var typeFields = type.GetFields(bindingFlags);
                foreach (var field in typeFields) options.Add(new Option(field.Name, false));
                var typeProperties = type.GetProperties(bindingFlags);
                foreach (var property in typeProperties) options.Add(new Option(property.Name, true));
                options.Sort();
            }

            internal class Option : IComparable<Option>
            {
                public string Name { get; }

                public bool IsProperty { get; }

                public Option(string name, bool isProperty)
                {
                    this.Name = name;
                    this.IsProperty = isProperty;
                }

                public int CompareTo(Option other) => string.CompareOrdinal(Name, other.Name);
            }

            internal void ShowAsDropDownMenu(Action<Option> action)
            {
                var menu = new GenericMenu();
                for (var i = 0; i < options.Count; i++)
                {
                    var option = options[i];
                    menu.AddItem(new GUIContent(option.Name + " [" + (option.IsProperty ? "property" : "field") + "]"), false, data => action((Option)data), option);
                }

                menu.ShowAsContext();
            }
        }
    }
}