/*
<copyright file="BGTreeViewSceneExplorer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTreeViewSceneExplorer : BGTreeView<BGTreeViewSceneExplorer.SceneObjectModel>
    {
        public BGTreeViewSceneExplorer() : base("Scene Objects")
        {
            Rebuild();
            HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 2;
        }

        public void Rebuild()
        {
            Roots.Clear();

            var scene2Node = new Dictionary<Scene, BGTreeNode<SceneObjectModel>>();
            var id2Go = new Dictionary<int, BGTreeNode<SceneObjectModel>>();

            var goList = Object.FindObjectsOfType<BGEntityGo>();
            if (goList != null)
                foreach (var go in goList)
                {
                    EnsureScene(go.gameObject, scene2Node);
                    Add(go, model => model.AddEntity(go), scene2Node, id2Go);
                }

            var bindersList = Object.FindObjectsOfType<BGDataBinderGoA>();
            if (bindersList != null)
                foreach (var go in bindersList)
                {
                    EnsureScene(go.gameObject, scene2Node);
                    Add(go, model =>
                    {
                        switch (go)
                        {
                            case BGDataBinderFieldGo fieldGo:
                                model.AddFieldBinder(fieldGo);
                                break;
                            case BGDataBinderTemplateGo templateGo:
                                model.AddTemplateBinder(templateGo);
                                break;
                            case BGDataBinderGraphGo graphGo:
                                model.AddGraphBinder(graphGo);
                                break;
                            case BGDataBinderBatchGo batchGo:
                                model.AddBatchBinder(batchGo);
                                break;
                        }
                    }, scene2Node, id2Go);
                }
            /*
            var fieldBinderList = Object.FindObjectsOfType<BGDataBinderFieldGo>();
            if (fieldBinderList != null)
            {
                foreach (var go in fieldBinderList)
                {
                    EnsureScene(go.gameObject, scene2Node);
                    Add(go, model => model.AddFieldBinder(go), scene2Node, id2Go);
                }
            }

            var templateBinderList = Object.FindObjectsOfType<BGDataBinderTemplateGo>();
            if (templateBinderList != null)
            {
                foreach (var go in templateBinderList)
                {
                    EnsureScene(go.gameObject, scene2Node);
                    Add(go, model => model.AddTemplateBinder(go), scene2Node, id2Go);
                }
            }
*/
        }

        private void EnsureScene(GameObject go, Dictionary<Scene, BGTreeNode<SceneObjectModel>> scene2Node)
        {
            var scene = go.scene;
            if (!scene2Node.ContainsKey(scene))
            {
                var root = new BGTreeNode<SceneObjectModel>(this, new SceneObjectModel(go.scene));
                scene2Node.Add(go.scene, root);
                Roots.Add(root);
            }
        }

        private void Add<T>(T go, Action<SceneObjectModel> action, Dictionary<Scene, BGTreeNode<SceneObjectModel>> scene2Node, Dictionary<int, BGTreeNode<SceneObjectModel>> id2Go) where T : Component
        {
            var instanceId = go.gameObject.GetInstanceID();
            if (id2Go.ContainsKey(instanceId)) action(id2Go[instanceId].Model);
            else
            {
                var parent = go.transform.parent;
                if (parent != null)
                {
                    var node = new BGTreeNode<SceneObjectModel>(this, new SceneObjectModel(go.gameObject));
                    action(node.Model);
                    id2Go.Add(go.gameObject.GetInstanceID(), node);

                    while (parent != null)
                    {
                        var parentInstanceId = parent.gameObject.GetInstanceID();
                        if (id2Go.ContainsKey(parentInstanceId))
                        {
                            node.Parent = id2Go[parentInstanceId];
                            break;
                        }

                        var parentNode = new BGTreeNode<SceneObjectModel>(this, new SceneObjectModel(parent.gameObject));
                        id2Go.Add(parent.gameObject.GetInstanceID(), parentNode);

                        node.Parent = parentNode;
                        node = parentNode;
                        parent = parent.gameObject.transform.parent;
                    }

                    if (node.Parent == null) node.Parent = scene2Node[go.gameObject.scene];
                }
                else
                {
                    var node = new BGTreeNode<SceneObjectModel>(this, new SceneObjectModel(go.gameObject)) { Parent = scene2Node[go.gameObject.scene] };
                    id2Go[node.Model.InstanceId] = node;
                    action(node.Model);
                }
            }
        }


        protected override void ItemUi(SceneObjectModel model, GUIStyle style, bool isCurrent)
        {
            BGEditorUtility.Horizontal(() =>
            {
                GUIStyle myStyle;
                Texture2D icon;
                if (model.HasEntities)
                {
                    icon = BGBinaryResources.BGEntityIcon.Texture;
                    myStyle = new GUIStyle(style)
                    {
                        padding = new RectOffset(21, style.padding.right, style.padding.top, style.padding.bottom)
                    };
                }
                else if (model.HasFieldBinders || model.HasTemplateBinders || model.HasGraphBinders || model.HasBatchBinders)
                {
                    icon = BGBinaryResources.BGBinderIcon.Texture;
                    myStyle = new GUIStyle(style)
                    {
                        padding = new RectOffset(21, style.padding.right, style.padding.top, style.padding.bottom)
                    };
                }
                else
                {
                    icon = null;
                    myStyle = new GUIStyle(style)
                    {
                        padding = new RectOffset(21, style.padding.right, style.padding.top, style.padding.bottom)
                    };
                }

                base.ItemUi(model, myStyle, isCurrent);


                if (BGEditorUtility.EventIsRepaint)
                {
                    if (icon != null)
                    {
                        var lastRect = GUILayoutUtility.GetLastRect();
                        var rect = new Rect(lastRect) { width = 21 };
                        GUI.Label(rect, new GUIContent("", icon));
                    }

                    if (BGValidation.On)
                        if (model.HasEntities || model.HasFieldBinders || model.HasTemplateBinders || model.HasBatchBinders)
                        {
                            BGValidationLog log = null;
                            if (model.HasEntities)
                            {
                                var attached = model.AttachedEntities;
                                if (attached.Any(go => go.Entity == null))
                                {
                                    log = log ?? new BGValidationLog();
                                    log.Add("Entity is not defined");
                                }
                            }

                            if (model.HasFieldBinders)
                            {
                                var attached = model.AttachedFieldBinders;
                                attached.ForEach(go =>
                                {
                                    if (go.Error == null) return;
                                    log = log ?? new BGValidationLog();
                                    log.Add(go.Error);
                                });
                            }

                            if (model.HasTemplateBinders)
                            {
                                var attached = model.AttachedTemplateBinders;
                                attached.ForEach(go =>
                                {
                                    if (go.Error == null) return;
                                    log = log ?? new BGValidationLog();
                                    log.Add(go.Error);
                                });
                            }

                            if (model.HasGraphBinders)
                            {
                                var attached = model.AttachedGraphBinders;
                                attached.ForEach(go =>
                                {
                                    try
                                    {
                                        var t = go.ValueToBind;
                                    }
                                    catch (Exception e)
                                    {
                                        log = log ?? new BGValidationLog();
                                        log.Add(e.Message ?? "unknown graph binder error");
                                    }
                                });
                            }

                            if (model.HasBatchBinders)
                            {
                                var attached = model.AttachedBatchBinders;
                                attached.ForEach(go =>
                                {
                                    if (go.Error == null) return;
                                    log = log ?? new BGValidationLog();
                                    log.Add(go.Error);
                                });
                            }

                            if (log != null) BGValidation.Show(BGValidation.GetErrorRectFromLastRect(), log);
                        }
                }
            });
        }

        public class SceneObjectModel : BGObjectWithNameI
        {
            private readonly BGId sceneId;
            public string Name { get; private set; }

//            public BGId EntityId;
            public readonly int InstanceId;
            public readonly bool isScene;

            public bool IsScene => isScene;

            public GameObject GameObject { get; private set; }

            public BGId Id
            {
                get
                {
                    if (isScene) return sceneId;

                    var bytes = new byte[16];
                    BitConverter.GetBytes(InstanceId).CopyTo(bytes, 0);
                    return new BGId(bytes);
                }
            }

            //--------------- BGEntityGo
            private List<BGEntityGo> attachedEntities;

            public List<BGEntityGo> AttachedEntities => attachedEntities;

            public bool HasEntities => !isScene && !BGUtil.IsEmpty(attachedEntities);

            //--------------- BGDataBinderFieldGo
            private List<BGDataBinderFieldGo> attachedFieldBinders;

            public List<BGDataBinderFieldGo> AttachedFieldBinders => attachedFieldBinders;

            public bool HasFieldBinders => !isScene && !BGUtil.IsEmpty(attachedFieldBinders);

            //--------------- BGDataBinderTemplateGo
            private List<BGDataBinderTemplateGo> attachedTemplateBinders;

            public List<BGDataBinderTemplateGo> AttachedTemplateBinders => attachedTemplateBinders;

            public bool HasTemplateBinders => !isScene && !BGUtil.IsEmpty(attachedTemplateBinders);

            //--------------- BGDataBinderGraphGo
            private List<BGDataBinderGraphGo> attachedGraphBinders;

            public List<BGDataBinderGraphGo> AttachedGraphBinders => attachedGraphBinders;

            public bool HasGraphBinders => !isScene && !BGUtil.IsEmpty(attachedGraphBinders);

            //--------------- BGDataBinderBatchGo
            private List<BGDataBinderBatchGo> attachedBatchBinders;

            public List<BGDataBinderBatchGo> AttachedBatchBinders => attachedBatchBinders;

            public bool HasBatchBinders => !isScene && !BGUtil.IsEmpty(attachedBatchBinders);

            public SceneObjectModel(Scene scene)
            {
                isScene = true;
                sceneId = BGId.NewId;
                Name = scene.name;
            }

            public SceneObjectModel(GameObject go)
            {
                GameObject = go;
                InstanceId = go.GetInstanceID();
                Name = go.name;
            }

            public void AddEntity(BGEntityGo go)
            {
                attachedEntities = attachedEntities ?? new List<BGEntityGo>();
                attachedEntities.Add(go);
            }

            public void AddFieldBinder(BGDataBinderFieldGo go)
            {
                attachedFieldBinders = attachedFieldBinders ?? new List<BGDataBinderFieldGo>();
                attachedFieldBinders.Add(go);
            }

            public void AddTemplateBinder(BGDataBinderTemplateGo go)
            {
                attachedTemplateBinders = attachedTemplateBinders ?? new List<BGDataBinderTemplateGo>();
                attachedTemplateBinders.Add(go);
            }

            public void AddGraphBinder(BGDataBinderGraphGo go)
            {
                attachedGraphBinders = attachedGraphBinders ?? new List<BGDataBinderGraphGo>();
                attachedGraphBinders.Add(go);
            }

            public void AddBatchBinder(BGDataBinderBatchGo go)
            {
                attachedBatchBinders = attachedBatchBinders ?? new List<BGDataBinderBatchGo>();
                attachedBatchBinders.Add(go);
            }
        }
    }
}