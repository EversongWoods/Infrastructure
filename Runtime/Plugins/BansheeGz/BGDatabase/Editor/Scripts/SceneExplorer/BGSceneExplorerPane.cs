/*
<copyright file="BGSceneExplorerPane.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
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
                            foreach (var go in attached)
                            {
                                var entity = go.Entity;

                                BGEditorUtility.Horizontal(() =>
                                {
                                    if (entity == null) GUILayout.Label(BGRichText.Highlight("Entity not defined", "red"), richTextStyle);
                                    else GUILayout.Label("Entity [" + BGRichText.Highlight(entity.Name) + "] of [" + BGRichText.Highlight(entity.MetaName) + "] type", richTextStyle);

                                    GUILayout.FlexibleSpace();
                                });
                            }
                        });

                    if (Model.HasFieldBinders)
                        BGEditorUtility.TabPanel("Attached field binders", () =>
                        {
                            var attached = Model.AttachedFieldBinders;
                            foreach (var go in attached)
                                BGEditorUtility.Horizontal(() =>
                                {
                                    var goError = go.Error;
                                    if (goError != null) GUILayout.Label(BGRichText.Highlight(goError, "red"), richTextStyle);
                                    else
                                    {
                                        var meta = BGRepo.I[go.MetaId];
                                        var entity = meta.GetEntity(go.EntityId);
                                        var fieldPath = go.FieldPath;
                                        var fieldPathAsString = fieldPath == null ? "[error!]" : fieldPath.ToString();
                                        if (string.IsNullOrEmpty(fieldPathAsString)) fieldPathAsString = "[error!]";

                                        GUILayout.Label("Binder for [" + BGRichText.Highlight(meta.Name + "@" + fieldPathAsString + "@" + entity.Name)
                                                                       + " >> " + BGRichText.Highlight(go.TargetAsString) + "]", richTextStyle);
                                    }

                                    GUILayout.FlexibleSpace();
                                });
                        });

                    if (Model.HasTemplateBinders)
                        BGEditorUtility.TabPanel("Attached template binders", () =>
                        {
                            var attached = Model.AttachedTemplateBinders;
                            foreach (var go in attached)
                                BGEditorUtility.Horizontal(() =>
                                {
                                    var goError = go.Error;
                                    if (goError != null) GUILayout.Label(BGRichText.Highlight(goError, "red"), richTextStyle);
                                    else BGEditorUtility.Label("Binder uses text template. Status ok.");

                                    GUILayout.FlexibleSpace();
                                });
                        });
                    if (Model.HasGraphBinders)
                        BGEditorUtility.TabPanel("Attached graph binders", () =>
                        {
                            var attached = Model.AttachedGraphBinders;
                            foreach (var go in attached)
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

                                    if (goError != null) GUILayout.Label(BGRichText.Highlight(goError, "red"), richTextStyle);
                                    else BGEditorUtility.Label("Binder uses a graph. Status ok.");

                                    GUILayout.FlexibleSpace();
                                });
                        });

                    if (Model.HasBatchBinders)
                        BGEditorUtility.TabPanel("Attached batch binders", () =>
                        {
                            var attached = Model.AttachedBatchBinders;
                            foreach (var go in attached)
                            {
                                if (go.TemplateBinders != null)
                                    foreach (var binder in go.TemplateBinders)
                                        BGEditorUtility.Horizontal(() =>
                                        {
                                            var goError = binder.Error;
                                            if (goError != null) GUILayout.Label(BGRichText.Highlight(goError, "red"), richTextStyle);
                                            else BGEditorUtility.Label("Binder uses text template. Status ok.");

                                            GUILayout.FlexibleSpace();
                                        });

                                if (go.FieldBinders != null)
                                    foreach (var binder in go.FieldBinders)
                                        BGEditorUtility.Horizontal(() =>
                                        {
                                            var goError = binder.Error;
                                            if (goError != null) GUILayout.Label(BGRichText.Highlight(goError, "red"), richTextStyle);
                                            else
                                            {
                                                //special field support?
                                                var meta = BGRepo.I[BGId.Parse(binder.MetaIdString)];
                                                var field = meta.GetField(BGId.Parse(binder.FieldIdString), false);
                                                var entity = meta.GetEntity(BGId.Parse(binder.EntityIdString));
                                                GUILayout.Label("Binder for [" + BGRichText.Highlight((field == null ? binder.FieldIdString : field.Name) + "@" + entity.Name + "@" + meta.Name)
                                                                               + " >> " + BGRichText.Highlight(binder.TargetComponent.name + '@' + binder.TargetAsString) + "]", richTextStyle);
                                            }
                                        });
                            }
                        });
                }
            }
        }
    }
}