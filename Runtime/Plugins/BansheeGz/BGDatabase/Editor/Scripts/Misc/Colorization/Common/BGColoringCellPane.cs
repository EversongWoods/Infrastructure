/*
<copyright file="BGColoringCellPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGColoringCellPane : BGView
    {
        private BGColoringEnumSplitPane enumSplitPane;
        private readonly BGColoringWindow window;
        private BGColoringRelationSplitPane relationSplitPane;

        protected BGColoringCellPane(BGColoringWindow window) => this.window = window;

        protected static void ShowPriority(BGColoringModelCell settings)
        {
            using (BGUsingEditor.LabelWidth(80))
            {
                var newPriority = EditorGUILayout.IntField("Priority", settings.Priority, BGStyle.Editor_textField, GUILayout.Width(140));
                if (settings.Priority != newPriority)
                {
                    settings.Priority = newPriority;
                    BGColoringWindow.InitAll();
                }
            }
        }

        protected void ShowEnumGui(BGColoringModelCell settings, BGMetaEntity meta)
        {
            BGField enumField = null;
            if (BGId.TryParse(settings.EnumModelNotNull.EnumFieldId, out var enumFieldId)) enumField = meta.GetField(enumFieldId, false);

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Enum field");
                if (GUILayout.Button(
                        enumField == null ? "[Not set]" : enumField.Name,
                        !(enumField is BGFieldEnumI) ? BGStyle.ButtonError : BGStyle.Button)
                   )
                {
                    BGColoringFieldChooser fieldChooser = null;
                    BGPopup.Popup("Choose a field", 240, 300, popup =>
                    {
                        if (fieldChooser == null)
                        {
                            fieldChooser = new BGColoringFieldChooser(meta, f => f is BGFieldEnumI)
                            {
                                HeightProvider = () => 300,
                                OnSelect = f =>
                                {
                                    settings.EnumModelNotNull.EnumFieldId = f?.Id.ToString();
                                    popup.Close();
                                }
                            };
                        }

                        fieldChooser.Gui();
                    });
                }

                GUILayout.FlexibleSpace();
            });
            if (enumField != null)
            {
                if (enumField is BGFieldEnumI fieldEnumI)
                {
                    if (enumSplitPane == null || enumSplitPane.model != settings ||
                        enumSplitPane.enumType != fieldEnumI.EnumType)
                        enumSplitPane = new BGColoringEnumSplitPane(settings, fieldEnumI.EnumType)
                            { HeightGetter = () => window.position.height };
                    enumSplitPane.Gui();
                }
                else BGEditorUtility.HelpBox($"Field [{enumField.Name}] is not an enum field!", MessageType.Warning);
            }
            else BGEditorUtility.HelpBox($"Enum field is not set!", MessageType.Warning);
        }

        protected void ShowRelationGui(BGColoringModelCell settings, BGMetaEntity meta)
        {
            BGField relationField = null;
            if (BGId.TryParse(settings.RelationModelNotNull.RelationFieldId, out var relationFieldId)) relationField = meta.GetField(relationFieldId, false);

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Relation field");
                if (GUILayout.Button(
                        relationField == null ? "[Not set]" : relationField.Name,
                        !(relationField is BGFieldRelationSingleContract) ? BGStyle.ButtonError : BGStyle.Button)
                   )
                {
                    BGColoringFieldChooser fieldChooser = null;
                    BGPopup.Popup("Choose a field", 240, 300, popup =>
                    {
                        if (fieldChooser == null)
                        {
                            fieldChooser = new BGColoringFieldChooser(meta, f => f is BGFieldRelationSingleContract)
                            {
                                HeightProvider = () => 300,
                                OnSelect = f =>
                                {
                                    settings.RelationModelNotNull.RelationFieldId = f?.Id.ToString();
                                    popup.Close();
                                }
                            };
                        }

                        fieldChooser.Gui();
                    });
                }

                GUILayout.FlexibleSpace();
            });
            if (relationField != null)
            {
                if (relationField is BGFieldRelationSingleContract fieldRelation)
                {
                    if (relationSplitPane == null || relationSplitPane.model != settings ||
                        relationSplitPane.meta.Id != fieldRelation.RelatedMeta.Id)
                        relationSplitPane = new BGColoringRelationSplitPane(settings, fieldRelation.RelatedMeta)
                            { HeightGetter = () => window.position.height };
                    relationSplitPane.Gui();
                }
                else BGEditorUtility.HelpBox($"Field [{relationField.Name}] is not a singleRelation field!", MessageType.Warning);
            }
            else BGEditorUtility.HelpBox($"Relation field is not set!", MessageType.Warning);
        }

        protected void ShowProviderGui(BGColoringModelCell settings)
        {
            BGEditorUtility.Horizontal(() =>
            {
                using (BGUsingEditor.LabelWidth(100))
                {
                    BGEditorUtility.TextField("Provider class", settings.Provider, value =>
                    {
                        settings.Provider = value;
                        BGColoringWindow.InitAll();
                    });
                }

                if (BGEditorUtility.Button("Check status", 120))
                {
                    string status;
                    if (string.IsNullOrEmpty(settings.Provider))
                        status = "ERROR!" + Environment.NewLine + "1) Type is not set" + Environment.NewLine + "2) BGCellColorProvider interface is NOT implemented ";
                    else
                    {
                        var type = BGUtil.GetType(settings.Provider);
                        if (type == null) status ="ERROR!" + Environment.NewLine +  "1) Type is not found" + Environment.NewLine + "2)BGCellColorProvider interface is NOT implemented ";
                        else
                        {
                            if (typeof(BGCellColorProvider).IsAssignableFrom(type))
                                status = "OK!" + Environment.NewLine + "1) Type is found!" + Environment.NewLine +
                                         "2) BGCellColorProvider interface is IMPLEMENTED!";
                            else status = "ERROR!" + Environment.NewLine + "1) Type is found!" + Environment.NewLine + "2) BGCellColorProvider interface is NOT implemented!";
                        }
                    }

                    BGEditorUtility.ShowInfo(status);
                }
            });
        }        
        
        protected void ShowGraphGui(BGColoringModelCell settings)
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Graph", 80);
                if (BGEditorUtility.Button("Edit", 80))
                {
                    BGCalcGraph graph;
                    if (settings.GraphModel == null || string.IsNullOrWhiteSpace(settings.GraphModel.Graph))
                    {
                        graph = BGCalcGraph.NewGraph(BGCalcTypeCodeRegistry.Color);
                    }
                    else
                    {
                        graph = BGCalcGraph.ExistingGraph();
                        graph.FromJsonString(settings.GraphModel.Graph);
                    }

                    var cont = new BGCalcGraphViewContext(graph, BGCalcTypeCodeRegistry.Color, BGCalcGraphTypeEnum.CalculatedField);
                    BGCalcWindow.OpenWindow(cont, () =>
                    {
                        settings.GraphModelNotNull.Graph = graph.ToJsonString();
                        BGColoringWindow.InitAll();
                    });
                }
                GUILayout.FlexibleSpace();
            });
        }
    }
}