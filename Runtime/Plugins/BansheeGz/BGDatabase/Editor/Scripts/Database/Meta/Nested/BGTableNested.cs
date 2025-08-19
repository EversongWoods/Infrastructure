/*
<copyright file="BGTableNested.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTableNested : BGTableEntities, BGHistoryManager.CustomHistoryManagerView
    {
        private readonly BGEntity owner;
        private readonly BGFieldRelationSingle relation;
        private int orphaned;

        private bool globalMode;

        private Action onGoBack;

        public Action OnGoBack
        {
            set => onGoBack = value;
        }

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

        public BGTableNested(BGEntityViewContext context, BGEntity owner, BGFieldRelationSingle relation) : base((BGMetaNested)relation.From, context)
        {
            this.owner = owner;
            this.relation = relation;
//            Provider = () => relation.GetRelatedIn(owner.Id).ToList();
            OnAdd = () => NewEntity().Name = BGEditorUtility.GenerateEntityName(relation.From);

            orphaned = Orphaned.Count;
            MarkDataDirty();
            Provider();
        }


        public override void Filter(List<BGEntity> data)
        {
            if (globalMode) return;
            if (relation == null) return;

            for (var i = data.Count - 1; i >= 0; i--)
            {
                var entity = data[i];
                if (!Equals(relation[entity.Index], owner)) data.RemoveAt(i);
            }
        }

        protected override BGEntity NewEntity() => ((BGMetaNested)relation.From).NewEntity(owner);

        public override void GetRowsForBatchDelete(int startRow, int endRow, HashSet<BGEntity> entities)
        {
            for (var i = startRow; i <= endRow; i++)
            {
                var entity = Meta[i];
                if (!Equals(relation[entity.Index], owner)) continue;
                if (deltaOn && dataProtectionUi.IsDeleteDisabled(entity.MetaId, entity.Id)) continue;
                entities.Add(entity);
            }
        }

        public override BGEntity Owner => owner;

        public override void To(BGRepoGuiState state)
        {
            if (Context.HistoryManager == null || Context.HistoryManager.Stack.Count <= 0) base.To(state);
            else
            {
                //nested
                var views = Context.HistoryManager.Stack.ToArray();
                state.Nested = new BGRepoGuiState.NestedTableInfo[views.Length];

                //last view is top view
                var lastView = views[views.Length - 1];
                if (lastView is BGTableEntities entities) state.DatabasePage = entities.pager.Page;

                //last item in array is the last view (currently active- this object)
                state.Nested[views.Length - 1] = new BGRepoGuiState.NestedTableInfo()
                {
                    MetaId = Meta.Id.ToString(),
                    Page = pager.Page,
                    OwnerId = owner.Id.ToString()
                };

                //all other in the middle in reverse order
                for (var i = views.Length - 2; i >= 0; i--)
                {
                    var view = views[i];
                    var tableEntities = (BGTableNested)view;

                    var index = views.Length - 2 - i;
                    state.Nested[index] = new BGRepoGuiState.NestedTableInfo()
                    {
                        MetaId = tableEntities.Meta.Id.ToString(),
                        Page = tableEntities.pager.Page,
                        OwnerId = tableEntities.owner.Id.ToString()
                    };
                }
            }
        }


        protected override void MoreControls()
        {
            var content = new GUIContent("Delete orphaned [" + orphaned + "]", "Orphaned rows are the rows, which relation to owner row is not set. " +
                                                                               "They are not visible from Editor UI, but can be accessed from the code.");
            if (orphaned <= 0 || !BGEditorUtility.Button(content)) return;

            orphaned = 0;
            Meta.DeleteEntities(new HashSet<BGEntity>(Orphaned));
        }

        protected override void OnHeaderDraw()
        {
            if (onGoBack == null) return;
            if (owner.IsDeleted)
            {
                //deleted
                onGoBack();
                BGEditorUtility.ExitGui();
            }

            var backTo = "Back to " + owner.Meta.Name + "[" + owner.Name + "]";

            if (GUILayout.Button(new GUIContent(backTo, BGBinaryResources.BGNavigateBack.Texture), BGStyle.ButtonBack, GUILayout.Height(BGEditorUtility.TableHeaderHeight)))
            {
                BGEntityNavigation.ClearForward();
                BGEntityNavigation.AddForward(this);
                onGoBack();
            }

            if (GUILayout.Button(globalMode ? "Show related rows only" : "Show all rows", BGStyle.ButtonBack, GUILayout.Height(BGEditorUtility.TableHeaderHeight)))
            {
                globalMode = !globalMode;
                Init();
            }
        }
    }
}