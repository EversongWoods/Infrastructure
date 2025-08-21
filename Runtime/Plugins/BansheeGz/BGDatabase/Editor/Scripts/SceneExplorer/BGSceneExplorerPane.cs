/*
<copyright file="BGSceneExplorerPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSceneExplorerPane : BGView
    {
        private GUIStyle richTextStyle;
        public BGTreeViewSceneExplorer.SceneObjectModel Model { get; set; }

        public override void Gui()
        {
            BGEditorUtility.Assign(ref richTextStyle, () => new GUIStyle { richText = true });

            if (Model == null) BGEditorUtility.HelpBox(BGUtil.Format("Choose object from hierarchy"), MessageType.Info);
            else
            {
                if (Model.IsScene) BGEditorUtility.HelpBox(BGUtil.Format("[$] is one of loaded scenes", Model.Name), MessageType.Info);
                else
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        if (BGEditorUtility.Button("Select", 80)) Selection.activeGameObject = Model.GameObject;

                        BGEditorUtility.Label(BGUtil.Format("[$]", Model.Name));
                    });

                    if (Model.HasEntities)
                        BGEditorUtility.TabPanel("Attached entities", () =>
                        {
                            var attached = Model.AttachedEntities;
                            for (var i = 0; i < attached.Count; i++)
                            {
                                var go = attached[i];
                                var entity = go.Entity;

                                var index = i;
                                BGEditorUtility.Horizontal(() =>
                                {
                                    var type = go.GetType().FullName;
                                    if (entity == null) GUILayout.Label("# " + index + ": C# type [" +type +"] " + BGRichText.Highlight("Entity not defined", "red"), richTextStyle);
                                    else GUILayout.Label("# " + index + ": C# type [" +type +"] Entity [" + BGRichText.Highlight(entity.Name) + "] of [" + BGRichText.Highlight(entity.MetaName) + "] type", richTextStyle);

                                    GUILayout.FlexibleSpace();
                                });
                            }
                        });

                    if (Model.HasFieldBinders)
                        BGEditorUtility.TabPanel("Attached field binders", () =>
                        {
                            var attached = Model.AttachedFieldBinders;
                            for (var i = 0; i < attached.Count; i++)
                            {
                                var go = attached[i];
                                var index = i;
                                BGEditorUtility.Horizontal(() =>
                                {
                                    var goError = go.Error;
                                    if (goError != null) GUILayout.Label("# " + index + ": " + BGRichText.Highlight(goError, "red"), richTextStyle);
                                    else
                                    {
                                        var meta = BGRepo.I[go.MetaId];
                                        var entity = meta.GetEntity(go.EntityId);
                                        var fieldPath = go.FieldPath;
                                        var fieldPathAsString = fieldPath == null ? "[error!]" : fieldPath.ToString();
                                        if (string.IsNullOrEmpty(fieldPathAsString)) fieldPathAsString = "[error!]";

                                        GUILayout.Label("# " + index + ": binder for [" + BGRichText.Highlight(meta.Name + "@" + fieldPathAsString + "@" + entity.Name)
                                                        + " >> " + BGRichText.Highlight(go.TargetAsString) + "]", richTextStyle);
                                    }

                                    GUILayout.FlexibleSpace();
                                });
                            }
                        });

                    if (Model.HasTemplateBinders)
                        BGEditorUtility.TabPanel("Attached template binders", () =>
                        {
                            var attached = Model.AttachedTemplateBinders;
                            for (var i = 0; i < attached.Count; i++)
                            {
                                var go = attached[i];
                                var index = i;
                                BGEditorUtility.Horizontal(() =>
                                {
                                    var goError = go.Error;
                                    if (goError != null) GUILayout.Label("# " + index + ": " + BGRichText.Highlight(goError, "red"), richTextStyle);
                                    else BGEditorUtility.Label("# " + index + ": " + "Status ok.");

                                    GUILayout.FlexibleSpace();
                                });
                            }
                        });
                    if (Model.HasGraphBinders)
                        BGEditorUtility.TabPanel("Attached graph binders", () =>
                        {
                            var attached = Model.AttachedGraphBinders;
                            for (var i = 0; i < attached.Count; i++)
                            {
                                var go = attached[i];
                                var index = i;
                                BGEditorUtility.Horizontal(() =>
                                {
                                    string goError = null;
                                    try
                                    {
                                        var t = go.ValueToBind;
                                    }
                                    catch (Exception e)
                                    {
                                        goError = e.Message ?? "unknown graph binder error";
                                    }

                                    if (goError != null) GUILayout.Label("# " + index + ": " + BGRichText.Highlight(goError, "red"), richTextStyle);
                                    else BGEditorUtility.Label("# " + index + ": Status ok.");

                                    GUILayout.FlexibleSpace();
                                });
                            }
                        });

                    if (Model.HasBatchBinders)
                        BGEditorUtility.TabPanel("Attached batch binders", () =>
                        {
                            var attached = Model.AttachedBatchBinders;
                            for (var i = 0; i < attached.Count; i++)
                            {
                                var go = attached[i];
                                BGEditorUtility.TabPanel("Batch binder # " + i, () =>
                                {
                                    var index = 0;
                                    if (go.TemplateBinders != null)
                                        for (var i1 = 0; i1 < go.TemplateBinders.Count; i1++)
                                        {
                                            var binder = go.TemplateBinders[i1];

                                            BGEditorUtility.Horizontal(() =>
                                            {
                                                var goError = binder.Error;
                                                if (goError != null) GUILayout.Label("# " + index++ + ": Template binder " + BGRichText.Highlight(goError, "red"), richTextStyle);
                                                else BGEditorUtility.Label("# " + index++ + ": Template binder. Status ok.");

                                                GUILayout.FlexibleSpace();
                                            });
                                        }

                                    if (go.FieldBinders != null)
                                        for (var i1 = 0; i1 < go.FieldBinders.Count; i1++)
                                        {
                                            var binder = go.FieldBinders[i1];
                                            BGEditorUtility.Horizontal(() =>
                                            {
                                                var goError = binder.Error;
                                                if (goError != null) GUILayout.Label("# " + index++ + ": Field binder " + BGRichText.Highlight(goError, "red"), richTextStyle);
                                                else
                                                {
                                                    //special field support?
                                                    var meta = BGRepo.I[BGId.Parse(binder.MetaIdString)];
                                                    var field = meta.GetField(BGId.Parse(binder.FieldIdString), false);
                                                    var entity = meta.GetEntity(BGId.Parse(binder.EntityIdString));
                                                    GUILayout.Label("# " + index++ + " Field binder for [" +
                                                                    BGRichText.Highlight((field == null ? binder.FieldIdString : field.Name) + "@" + entity.Name + "@" + meta.Name)
                                                                    + " >> " + BGRichText.Highlight(binder.TargetComponent.name + '@' + binder.TargetAsString) + "]", richTextStyle);
                                                }
                                            });
                                        }

                                    if (go.GraphBinders != null)
                                        for (var i1 = 0; i1 < go.GraphBinders.Count; i1++)
                                        {
                                            var binder = go.GraphBinders[i1];
                                            BGEditorUtility.Horizontal(() =>
                                            {
                                                var goError = binder.Error;
                                                if (goError != null) GUILayout.Label("# " + index++ + ": Graph binder " + BGRichText.Highlight(goError, "red"), richTextStyle);
                                                else
                                                {
                                                    BGEditorUtility.Label("# " + index++ + ": Graph binder. Status ok.");
                                                }
                                            });
                                        }
                                });
                            }
                        });
                }
            }
        }
    }
}