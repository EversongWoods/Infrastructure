/*
<copyright file="BGSplitPaneMeta.cs" company="Origine">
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
    public partial class BGSplitPaneMeta : BGSplitPaneWithDelegates, BGRepoGuiState.Statable, BGPaneMeta.MetaStructureI
    {
        public event Action<BGMetaObject> OnChange;

        private BGTreeViewMeta metaTree;
        private string metaName;
        private bool treeUpdateRequest;
        private BGMetaEntity currentMetaRequested;
        private bool resetRequest;

        private void Init(bool force)
        {
            if (metaTree != null && !force) return;
            var addableMetas = BGMetaManagerA.TopLevelMetas.FindAll(type => 
                !string.IsNullOrEmpty(BGUtil.GetAttribute<BGMetaEntity.MetaDescriptor>(type, true).Name)
                && !typeof(BGMetaReplacementI).IsAssignableFrom(type));
            var addableMetaNames = addableMetas.ConvertAll(BGAttribute.GetName).ToList();
            var metaTypeIndex = addableMetaNames.FindIndex(s => "row".Equals(s));

            //meta views
            addableMetas.Add(typeof(BGMetaView));
            addableMetaNames.Add("view");

            //-------------------- add views
            var scrollPosition = metaTree == null ? Vector2.zero : metaTree.ScrollView.Position;
            metaTree = new BGTreeViewMeta(new BGTreeViewMeta.TreeConfig
            {
                IncludeViews = true,
                KeysNavigationSelect = SelectAndNavigate
            })
            {
                OnSelect = meta =>
                {
                    RightView.Delegate = null;
                    if (meta != null) SetRight(meta);

                    GUIUtility.keyboardControl = 0; //refresh
                    OnChange?.Invoke(meta);
                },
                HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - 25
            };
            if (!BGDeltaManager.Ok)
            {
                metaTree.OnAdd = () =>
                {
                    var transferFocus = new BGTableFocusController.TransferFocus();
                    BGPopup.Popup("Add meta", 400, 140, popup =>
                    {
                        transferFocus.Start();
                        metaName = EditorGUILayout.TextField("Meta name", metaName, BGStyle.Editor_textField);
                        transferFocus.End();

                        metaTypeIndex = EditorGUILayout.Popup("Meta type", metaTypeIndex, addableMetaNames.ToArray(), BGStyle.Editor_MiniPopup);

                        var metaType = addableMetas[metaTypeIndex];
                        BGMetaManagerA.AddHandler addHandler = null;
                        if (metaType != typeof(BGMetaView))
                        {
                            var metaManager = BGMetaManagerA.GetManager(metaType);
                            addHandler = metaManager.GetAddHandler();
                            addHandler?.OnGui();
                        }

                        BGEditorUtility.Horizontal(() =>
                        {
                            GUILayout.FlexibleSpace();
                            if (GUILayout.Button("Close", BGStyle.Button)) popup.Close();
                            else
                            {
                                if (GUILayout.Button("Add", BGStyle.Button))
                                {
                                    BGMetaObject meta = null;
                                    try
                                    {
                                        var error = BGPaneMeta.CheckMetaNameCaseInsensitive(metaName);
                                        if (error == null) error = BGUtil.CheckNameForNewMetaObject(metaName);
                                        if (error != null) throw new Exception(error);

                                        //view
                                        if (metaType == typeof(BGMetaView)) meta = new BGMetaView(BGRepo.I, metaName);
                                        else
                                        {
                                            //meta
                                            if (addHandler == null) meta = BGUtil.Create<BGMetaEntity>(metaType, false, BGRepo.I, metaName);
                                            else meta = addHandler.AddMeta(metaName);
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        if (e is ExitGUIException) throw;
                                        BGEditorUtility.Exit("Unable to create: $", BGEditorUtility.GetMessage(e));
                                    }

                                    popup.Close();

                                    metaTree.Rebuild();
                                    metaTree.Selected = meta;
                                }
                            }
                        });
                    });
                };
                metaTree.ScrollView.Position = scrollPosition;

                metaTree.OnDelete = item =>
                {
                    BGEditorUtility.ExitIf(item.System, "System meta can not be deleted.");
                    BGEditorUtility.ExitIf(!string.IsNullOrEmpty(item.Addon), "Meta is used by addon: $. Disable the addon to remove this meta", item.Addon);

                    string message;
                    switch (item)
                    {
                        case BGMetaEntity _:
                        {
                            var canBeDeleted = BGMetaManagerA.GetManager(item.GetType()).CanBeDeleted;
                            BGEditorUtility.ExitIf(!string.IsNullOrEmpty(canBeDeleted), canBeDeleted);
                            message = BGUtil.Format("You are about to delete [$] meta and $ entity(s) of this meta. Are you sure?", item.Name, "" + ((BGMetaEntity)item).CountEntities);
                            break;
                        }
                        case BGMetaView _:
                            message = $"You are about to delete [{item.Name}] view. Are you sure?";
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(item));
                    }

                    BGEditorUtility.Confirm(message, () =>
                    {
                        if (BGEditorUtility.CatchException(metaTree.Selected.Delete)) return;
                        metaTree.Rebuild();
                        metaTree.Selected = null;
                    });
                };
            }

            LeftView.Delegate = metaTree;
        }

        public void UpdateTree() => treeUpdateRequest = true;
        public void ResetRequest() => resetRequest = true;

        public BGMetaEntity Current
        {
            set => currentMetaRequested = value;
        }

        private void SetRight(BGMetaObject metaObject)
        {
            switch (metaObject)
            {
                case BGMetaEntity meta:
                    RightView.Delegate = BGMetaManagerA.GetManager(meta.GetType()).GetMetaView(meta);
                    if (RightView.Delegate is BGPaneMeta paneMeta) paneMeta.MetaStructure = this;
                    break;
                case BGMetaView view:
                    RightView.Delegate = new BGViewPane(view);
                    break;
            }
        }

        public override void Gui()
        {
            if (resetRequest) ResetAndKeepState();
            Init(false);
            try
            {
                if (treeUpdateRequest)
                {
                    treeUpdateRequest = false;
                    metaTree.Rebuild();
                    if (currentMetaRequested != null)
                    {
                        var meta = currentMetaRequested;
                        currentMetaRequested = null;
                        SelectAndNavigate(meta);
                    }

                    GUIUtility.ExitGUI();
                }

                base.Gui();
            }
            catch (BGMetaManagerA.MetaStructureChanged e)
            {
                Rebuild(e.SelectedMeta);
                GUIUtility.ExitGUI();
            }
        }

        public void Rebuild(BGMetaEntity meta)
        {
            metaTree.Rebuild();
            if (meta != null) metaTree.Selected = meta;
            BGRepoWindow.RepaintInstance();
        }

        public override float GetLeftWidth() => BGSettingsEditor.Model.ConfigLeftWidth;

        public override void SetLeftWidth(float width)
        {
            BGSettingsEditor.Model.ConfigLeftWidth = width;
            BGSettingsEditor.FireChange();
        }

        private void ResetAndKeepState()
        {
            var oldPane = RightView.Delegate as BGPaneEntityMeta;
            Reset();
            if (oldPane != null && RightView.Delegate is BGPaneEntityMeta newPane) newPane.Restore(oldPane);
        }

        public override void Reset()
        {
            resetRequest = false;
            var selectedMeta = metaTree?.Selected?.Id ?? BGId.Empty;
            Init(true);
            metaTree.Rebuild();
            if (metaTree.Roots.Count > 0 && !selectedMeta.IsEmpty)
            {
                var treeNode = metaTree.Find(meta => meta.Id == selectedMeta);
                if (treeNode != null)
                {
                    metaTree.SetSelected(treeNode.Model, false);
                    SetRight(treeNode.Model);
                }
                else RightView.Delegate = null;
            }
            else RightView.Delegate = null;
        }

        //================================================================================================
        //                                              State
        //================================================================================================
        public void To(BGRepoGuiState state)
        {
            if (metaTree != null)
            {
                var selected = metaTree.Selected;
                state.ConfigCurrentMetaId = selected?.Id.ToString();
            }
        }

        public void From(BGRepoGuiState state)
        {
            Init(false);

            var id = state.GetId(state.ConfigCurrentMetaId);
            try
            {
                if (id != BGId.Empty)
                {
                    var selected = BGRepo.I.GetMeta(id) ?? (BGMetaObject)BGRepo.I.GetView(id);
                    if (selected != null) SelectAndNavigate(selected);
                }
            }
            catch (ExitGUIException)
            {
                // ignored
            }
        }

        public void SelectAndNavigate(BGMetaObject meta)
        {
            var targetIndex = -1;
            var roots = metaTree.Roots;
            var index = 0;
            foreach (var root in roots)
            {
                if (Equals(root.Model, meta))
                {
                    targetIndex = index;
                    break;
                }

                index++;
                if (IterateChildren(root.Children, meta, ref index, ref targetIndex)) break;
            }

            if (targetIndex != -1 && BGRepoWindow.Active)
            {
                BGRepoWindow.Instance.Offset(metaTree.ScrollView, targetIndex);
                metaTree.Selected = meta;
            }
        }

        private bool IterateChildren(List<BGTreeNode<BGMetaObject>> children, BGMetaObject meta, ref int index, ref int targetIndex)
        {
            if (children == null || children.Count <= 0) return false;

            foreach (var child in children)
            {
                if (Equals(child.Model, meta))
                {
                    targetIndex = index;
                    return true;
                }

                index++;

                if (IterateChildren(child.Children, meta, ref index, ref targetIndex)) return true;
            }

            return false;
        }
    }
}