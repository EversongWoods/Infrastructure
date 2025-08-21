/*
<copyright file="BGSplitPaneDatabase.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSplitPaneDatabase : BGSplitPaneWithDelegates, BGRepoGuiState.Statable
    {
        private readonly BGListViewMeta typesList;
        public event Action<BGMetaEntity> OnChange;

        public BGSplitPaneDatabase()
        {
            typesList = new BGListViewMeta
            {
                OnSelect = meta =>
                {
                    if (!BGEntityNavigation.IgnoreNavigation && RightView.Delegate is BGTableEntities table)
                    {
                        BGEntityNavigation.ClearForward();
                        BGEntityNavigation.AddBack(table);
                    }

                    RightView.Delegate?.Dispose();
                    RightView.Delegate = null;
                    if (meta?.Meta != null) SetRight(meta.Id);
                    GUIUtility.keyboardControl = 0; //refresh
                    if (meta?.Meta != null) OnChange?.Invoke(meta.Meta);
                }
            };
            //set views
            LeftView.Delegate = typesList;
        }

        public void Select(BGEntityNavigation.RowPointer pointer)
        {
            var meta = pointer.GetMeta();
            if (meta == null) throw new Exception($"Can not find meta with id {pointer.MetaId}");
            var entity = meta.GetEntity(pointer.EntityId);
            if (pointer is BGEntityNavigation.ReverseRelationPointer relationPointer)
            {
                //some table under some relation
                var metaToSelect = BGRepo.I.GetMeta(relationPointer.topMetaId);
                if (metaToSelect == null) throw new Exception($"Can not find meta with id {relationPointer.topMetaId}");
                var relation = meta.GetField(relationPointer.relationId, false);
                if (relation == null) throw new Exception($"Can not find relation with id {relationPointer.ownerMetaId} at meta {meta.Name}");
                var ownerMeta = BGRepo.I.GetMeta(relationPointer.ownerMetaId);
                if (ownerMeta == null) throw new Exception($"Can not find meta with id {relationPointer.ownerMetaId}");
                var owner = ownerMeta.GetEntity(relationPointer.ownerEntityId);
                if (owner == null) throw new Exception($"Can not find entity with id {relationPointer.ownerEntityId} at meta {metaToSelect.Name}");


                if (metaToSelect is BGMetaNestedContract metaNested) metaToSelect = metaNested.TopLevelOwner;
                if (!Select(metaToSelect)) return;

                if (RightView.Delegate != null)
                {
                    var table = (BGTableEntities)RightView.Delegate;
                    if (table.CreatePointer().Compatible(pointer))
                    {
                        if (entity != null) table.Select(entity);
                    }
                    else
                    {
                        var relationTable = BGReverseRelationColumn.GetRelationTable((BGAbstractRelationI)relation, owner, RightView);
                        RightView.Delegate = relationTable;
                        if (entity != null) relationTable.Select(entity);
                    }
                }
            }
            else if (meta is BGMetaNestedContract nestedMeta)
            {
                //nested row 
                var metaToSelect = meta;

                BGEntity owner = null;
                if (pointer is BGEntityNavigation.NestedPointer nestedPointer) owner = nestedPointer.GetOwner();
                if (owner == null && entity != null) owner = nestedMeta.OwnerRelation[entity.Index];
                // if (owner == null) throw new Exception("Can not select a nested entity without owner entity object");

                if (metaToSelect is BGMetaNestedContract metaNested) metaToSelect = metaNested.TopLevelOwner;
                if (!Select(metaToSelect)) return;

                if (owner != null && RightView.Delegate != null)
                {
                    var table = (BGTableEntities)RightView.Delegate;
                    if (entity != null)
                    {
                        if (table.CreatePointer().Compatible(pointer)) table.Select(entity);
                        else
                        {
                            var tableNested = new BGTableNested(table.Context, nestedMeta.OwnerRelation[entity.Index], nestedMeta.OwnerRelation);
                            RightView.Delegate = tableNested;
                            tableNested.Select(entity);
                        }
                    }
                    else
                    {
                        var tableNested = new BGTableNested(table.Context, owner, nestedMeta.OwnerRelation);
                        RightView.Delegate = tableNested;
                    }
                }
            }
            else
            {
                //Regular row table
                if (!Select(meta)) return;
                if (RightView.Delegate != null)
                {
                    if (RightView.Delegate is BGTableEntities table && table.CreatePointer().Compatible(pointer))
                    {
                        if (entity != null) table.Select(entity);
                    }
                    else
                    {
                        SetRight(meta.Id);
                        if (entity != null && RightView.Delegate is BGTableEntities newTable) newTable.Select(entity);
                    }
                }
            }

            OnChange?.Invoke(meta);
        }

        private bool Select(BGMetaEntity metaToSelect)
        {
            //select meta in left view
            var metaList = typesList.Provider();
            var index = metaList.FindIndex(model => !model.IsSeparator && model.Meta.Id == metaToSelect.Id);
            if (index == -1) return false;
            try
            {
                var current = typesList.Selected;
                var noChange = Equals(metaToSelect, current?.Meta) && RightView.Delegate is BGTableEntities entitiesTable && entitiesTable.Meta != null && entitiesTable.Meta.Id == metaToSelect.Id;
                if (noChange) BGEntityNavigation.IgnoreNavigation = true;
                typesList.SelectAndNavigate(metaToSelect);
            }
            catch (ExitGUIException)
            {
                //ignore
            }
            finally
            {
                BGEntityNavigation.IgnoreNavigation = false;
            }

            return true;
        }

        //================================================================================================
        //                                              Methods
        //================================================================================================

        private void SetRight(BGId metaId)
        {
            RightView.Delegate?.Dispose();
            var meta = BGRepo.I.GetMeta(metaId);
            RightView.Delegate = meta != null && meta.Repo.HasMeta(meta.Id) && !meta.IsDeleted && !(meta is BGMetaNestedContract)
                ? BGMetaManagerA.GetManager(meta.GetType()).GetEntityView(meta, new BGEntityViewContext(BGEntityViewContext.ModeEnum.Table, null, RightView))
                : null;
        }

        public override float GetLeftWidth() => BGSettingsEditor.Model.DatabaseLeftWidth;

        public override void SetLeftWidth(float width)
        {
            BGSettingsEditor.Model.DatabaseLeftWidth = width;
            BGSettingsEditor.FireChange();
        }

        public override void Reset()
        {
            var rightState = RightView.Delegate is BGRepoGuiState.Statable ? new BGRepoGuiState() : null;
            if (rightState != null) (RightView.Delegate as BGRepoGuiState.Statable).To(rightState);
            if (typesList != null)
            {
                if (typesList.Selected != null) SetRight(typesList.Selected.Id);
                typesList.Reset();
            }

            RightView.Delegate?.Reset();
            if (rightState != null && RightView.Delegate is BGRepoGuiState.Statable withState) withState.From(rightState);
        }

        public override void Gui()
        {
            try
            {
                base.Gui();
            }
            catch (MetaNotFoundException)
            {
                SetRight(BGId.Empty);
                BGEditorUtility.ExitGui();
            }
        }

        //================================================================================================
        //                                              State
        //================================================================================================

        public void To(BGRepoGuiState state)
        {
            if (typesList != null)
            {
                var selected = typesList.Selected;
                state.DatabaseCurrentMetaId = selected?.Id.ToString();
            }

            if (RightView.Delegate is BGRepoGuiState.Statable view) view.To(state);
        }

        public void From(BGRepoGuiState state)
        {
            var id = state.GetId(state.DatabaseCurrentMetaId);
            try
            {
                if (id != BGId.Empty && typesList != null)
                {
                    var model = typesList.FindMetaModel(id);
                    if (model != null) typesList.Selected = model;
                }
            }
            catch (ExitGUIException)
            {
                // ignored
            }

            if (RightView.Delegate is BGRepoGuiState.Statable withState) withState.From(state);
        }

        public class MetaNotFoundException : Exception
        {
        }
    }
}