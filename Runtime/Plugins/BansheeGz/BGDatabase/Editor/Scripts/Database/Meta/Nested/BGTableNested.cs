/*
<copyright file="BGTableNested.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTableNested : BGTableEntities //, BGHistoryManager.CustomHistoryManagerView
    {
        private readonly BGEntity owner;
        private readonly BGFieldRelationSingleContract relation;
        private readonly BGTableEntities parentTable;
        private int orphaned;

        private bool globalMode;

        /*
        private Action onGoBack;

        public Action OnGoBack
        {
            set => onGoBack = value;
        }
        */

        private List<BGEntity> Orphaned
        {
            get
            {
                var result = new List<BGEntity>();
                Meta.ForEachEntity(entity =>
                {
                    if (relation[entity.Index] == null) result.Add(entity);
                });
                return result;
            }
        }

        public BGTableNested(BGEntityViewContext context, BGEntity owner, BGFieldRelationSingleContract relation,
            BGTableEntities parentTable = null, EditorWindow window = null)
            : base(relation.Meta, context, window)
        {
            this.owner = owner;
            this.relation = relation;
            this.parentTable = parentTable;
            orphaned = Orphaned.Count;
            MarkDataDirty();
            Provider();
        }

        public override void AddEntity()
        {
            NewEntity().Name = BGEditorUtility.GenerateEntityName(relation.Meta);
        }

        public override void Filter(List<BGEntity> data)
        {
            if (globalMode) return;
            if (relation == null || owner == null) return;

            for (var i = data.Count - 1; i >= 0; i--)
            {
                var entity = data[i];
                if (!Equals(relation[entity.Index], owner)) data.RemoveAt(i);
            }
        }

        public override BGEntity NewEntity() => ((BGMetaNestedContract)relation.Meta).NewEntity(owner);

        public override void GetRowsForBatchDelete(int startRow, int endRow, HashSet<BGEntity> entities)
        {
            for (var i = startRow; i <= endRow; i++)
            {
                var entity = Meta[i];
                if (!Equals(relation[entity.Index], owner)) continue;
                if (deltaOn && DataProtectionUi.IsDeleteDisabled(entity.MetaId, entity.Id)) continue;
                entities.Add(entity);
            }
        }

        public override BGEntity Owner => owner;

        public override void To(BGRepoGuiState state)
        {
            if (Context.parentView == null) base.To(state);
            else
            {
                //nested
                state.RRelationId = null;
                state.RRelationTopMetaId = null;
                state.RRelationMetaId = null;
                state.RRelationOwnerMetaId = null;
                state.RRelationOwnerEntityId = null;

                if (Context.parentView.Delegate is BGTableEntities entities) state.DatabasePage = entities.Pager.Page;
                state.Nested = new BGRepoGuiState.NestedTableInfo[1];
                state.Nested[0] = new BGRepoGuiState.NestedTableInfo()
                {
                    MetaId = Meta.Id.ToString(),
                    Page = Pager.Page,
                    OwnerId = owner.Id.ToString()
                };
            }
        }

        public override BGEntityNavigation.RowPointer CreatePointer()
        {
            //why this check????
            if (!LastEditRequestEntityId.IsEmpty) return base.CreatePointer();
            return new BGEntityNavigation.NestedPointer(Meta.Id, owner.Id);
        }


        public override void MoreControls()
        {
            if (orphaned <= 0) return;

            if (!BGEditorUtility.Button(new GUIContent("Delete orphaned [" + orphaned + "]", "Orphaned rows are the rows, which relation to owner row is not set. " +
                                                                                             "They are not visible from Editor UI, but can be accessed from the code."))) return;

            orphaned = 0;
            Meta.DeleteEntities(new HashSet<BGEntity>(Orphaned));
        }

        public override void OnHeaderDraw()
        {
            if (Context.parentView != null && !DisableNavigationButtons)
            {
                if (owner.IsDeleted)
                {
                    //deleted
                    Context.parentView.Delegate = parentTable;
                    BGEditorUtility.ExitGui();
                }

                var backTo = "Back to " + owner.Meta.Name + "[" + owner.Name + "]";

                if (GUILayout.Button(new GUIContent(backTo, BGBinaryResources.BGNavigateBack.Texture), BGStyle.ButtonBack, GUILayout.Height(BGEditorUtility.TableHeaderHeight)))
                {
                    //what's this??
                    // BGEntityNavigation.ClearForward();
                    BGEditorUtility.ResetHotControl();
                    BGEntityNavigation.AddForward(this);
                    if (parentTable != null) Context.parentView.Delegate = parentTable;
                    else BGEntityNavigation.Navigate(BGEntityNavigation.GetPointer(owner), BGEntityNavigation.EffectOrigin.Buttons);
                }
            }

            if (GUILayout.Button(globalMode ? "Show related rows only" : "Show all rows", BGStyle.ButtonBack, GUILayout.Height(BGEditorUtility.TableHeaderHeight)))
            {
                globalMode = !globalMode;
                Init();
            }
        }
    }
}