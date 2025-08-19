/*
<copyright file="BGSplitPaneDatabase.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSplitPaneDatabase : BGSplitPaneWithDelegates, BGRepoGuiState.Statable
    {
        private readonly BGListViewMeta typesList;

        public BGSplitPaneDatabase()
        {
            //left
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
                    if (meta == null) return;
                    SetRight(meta.Id);
                    GUIUtility.keyboardControl = 0; //refresh
                }
            };

            //set views
            LeftView.Delegate = typesList;
        }

        public void Select(BGMetaEntity meta, BGEntity entity, BGEntity owner = null)
        {
            BGMetaEntity metaToSelect;
            BGEntity entityToSelect;
            List<BGEntity> path = null;
            if (meta is BGMetaNested)
            {
                if (entity == null && owner == null) throw new Exception("Can not select a nested entity without entity object");

                BGEntity currentEntity;
                if (entity == null)
                {
                    path = new List<BGEntity>() { owner, entity };
                    currentEntity = owner;
                }
                else
                {
                    path = new List<BGEntity>() {entity };
                    currentEntity = entity;    
                }
                

                while (currentEntity.Meta is BGMetaNested metaNested)
                {
                    var newCurrentEntity = metaNested.OwnerRelation[currentEntity.Index];
                    currentEntity = newCurrentEntity ?? throw new Exception("Can not find parent entity for " + currentEntity.FullName);
                    path.Insert(0, currentEntity);
                }

                entityToSelect = path[0];
                metaToSelect = entityToSelect.Meta;
            }
            else
            {
                metaToSelect = meta;
                entityToSelect = entity;
            }

            //select meta
            var metaList = typesList.Provider();
            var found = metaList.Contains(metaToSelect);
            if (!found) throw new Exception($"Meta [{metaToSelect.Name}] is not found or hidden");
            try
            {
                var noChange = Equals(metaToSelect, typesList.Selected);
                if (noChange) BGEntityNavigation.IgnoreNavigation = true;
                typesList.SelectAndNavigate(metaToSelect);
            }
            catch (ExitGUIException e)
            {
                //ignore
            }
            finally
            {
                BGEntityNavigation.IgnoreNavigation = false;
            }

            //select entity
            if (entityToSelect != null && RightView.Delegate != null)
            {
                var table = (BGTableEntities)RightView.Delegate;
                table.Select(entityToSelect);

                if (meta is BGMetaNested nestedMeta)
                {
                    for (var i = 1; i < path.Count; i++)
                    {
                        var nestedEntity = path[i];
                        var parentEntity = path[i - 1];
                        var backToMessage = parentEntity.Meta.Name + "[" + parentEntity.Name + "]";
                        BGTableNested tableNested;
                        if (nestedEntity == null)
                        {
                            //no current entity selected
                            if (i == path.Count - 1) tableNested = new BGTableNested(table.Context, parentEntity, nestedMeta.OwnerRelation);
                            else throw new Exception("Unexpected error: nestedEntity is null");
                        }
                        else
                        {
                            tableNested = new BGTableNested(table.Context, parentEntity, ((BGMetaNested)nestedEntity.Meta).OwnerRelation);
                            tableNested.Select(nestedEntity);
                        }

                        table.Context.HistoryManager.Push(backToMessage, tableNested);
                    }
                }
            }
        }

        //================================================================================================
        //                                              Methods
        //================================================================================================

        private void SetRight(BGId metaId)
        {
            RightView.Delegate?.Dispose();
            var meta = BGRepo.I.GetMeta(metaId);
            RightView.Delegate = meta != null && meta.Repo.HasMeta(meta.Id) && !meta.IsDeleted
                ? BGMetaManagerA.GetManager(meta.GetType()).GetEntityView(meta, new BGEntityViewContext(BGEntityViewContext.ModeEnum.Table, new BGHistoryManager(RightView)))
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
            if (typesList.Selected != null) SetRight(typesList.Selected.Id);
            RightView.Delegate?.Reset();
            typesList.Reset();
            if (rightState != null && RightView.Delegate is BGRepoGuiState.Statable withState) withState.From(rightState);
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
                if (id != BGId.Empty && typesList != null) typesList.Selected = BGRepo.I.GetMeta(id);
            }
            catch (ExitGUIException)
            {
                // ignored
            }

            if (RightView.Delegate is BGRepoGuiState.Statable withState) withState.From(state);
        }
    }
}