/*
<copyright file="BGSplitPaneMeta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSplitPaneMeta : BGSplitPaneWithDelegates, BGRepoGuiState.Statable, BGPaneMeta.MetaStructureI
    {
        private BGTreeViewMeta metaTree;
        private string metaName;
        private bool treeUpdateRequest;

        private void Init(bool force)
        {
            if (metaTree != null && !force) return;
            var addableMetas = BGMetaManagerA.TopLevelMetas.FindAll(type => !string.IsNullOrEmpty(BGUtil.GetAttribute<BGMetaEntity.MetaDescriptor>(type).Name));
            var addableMetaNames = addableMetas.ConvertAll(BGAttribute.GetName).ToList();
            var metaTypeIndex = addableMetaNames.FindIndex(s => "row".Equals(s));
            
            //meta views
            addableMetas.Add(typeof(BGMetaView));
            addableMetaNames.Add("view");

            //-------------------- add views
            metaTree = new BGTreeViewMeta(new BGTreeViewMeta.TreeConfig()
            {
                IncludeViews = true
            })
            {
                OnSelect = meta =>
                {
                    RightView.Delegate = null;
                    if (meta == null) return;

                    SetRight(meta);
                    GUIUtility.keyboardControl = 0; //refresh
                }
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
            Init(false);
            try
            {
                if (treeUpdateRequest)
                {
                    treeUpdateRequest = false;
                    throw new BGMetaManagerA.MetaStructureChanged();
                }
                base.Gui();
            }
            catch (BGMetaManagerA.MetaStructureChanged)
            {
                metaTree.Rebuild();
                GUIUtility.ExitGUI();
            }
        }

        public override float GetLeftWidth()
        {
            return BGSettingsEditor.Model.ConfigLeftWidth;
        }

        public override void SetLeftWidth(float width)
        {
            BGSettingsEditor.Model.ConfigLeftWidth = width;
            BGSettingsEditor.FireChange();
        }

        public override void Reset()
        {
            var selectedMeta = metaTree?.Selected?.Id ?? BGId.Empty;
            Init(true);
            metaTree.Rebuild();
            if (metaTree.Roots.Count > 0 && !selectedMeta.IsEmpty)
            {
                var treeNode = metaTree.Find(meta => meta.Id == selectedMeta);
                if (treeNode != null) metaTree.Selected = treeNode.Model;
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
                if (id != BGId.Empty) metaTree.Selected = BGRepo.I.GetMeta(id) ?? (BGMetaObject) BGRepo.I.GetView(id);
            }
            catch (ExitGUIException)
            {
                // ignored
            }
        }
    }
}