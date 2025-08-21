/*
<copyright file="BGReverseRelationRowTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGReverseRelationRowTable : BGTableRow
    {
        private readonly BGAbstractRelationI relation;
        private readonly BGEntity parentEntity;
        private readonly BGField field;
        private readonly BGTableEntities parentTable;
        private readonly BGId topMetaId;

        public BGId TopMetaId => topMetaId;

        public BGReverseRelationRowTable(BGId topMetaId, BGAbstractRelationI relation, BGEntityViewContext context, BGEntity parentEntity, BGTableEntities parentTable, EditorWindow window) 
            : base(((BGField)relation).Meta, context, window)
        {
            this.topMetaId = topMetaId;
            this.relation = relation;
            this.field = (BGField)relation;
            this.parentEntity = parentEntity;
            this.parentTable = parentTable;
            MarkDataDirty();
        }

        public override void Filter(List<BGEntity> list) => Filter(list, relation, parentEntity);

        public override void AddEntity() => NewEntity();

        public override BGEntity NewEntity()
        {
            return field.Meta.NewEntity(new BGMetaEntity.NewEntityContext(newEntity =>
            {
                newEntity.Name = BGEditorUtility.GenerateEntityName(newEntity.Meta);
                field.SetValue(newEntity.Index, parentEntity);
            }));
        }

        public override void OnHeaderDraw() => OnHeaderDraw(this, parentEntity, parentTable);

        public override BGEntityNavigation.RowPointer CreatePointer() => CreatePointer(topMetaId, field, LastEditRequestEntityId, parentEntity);

        public override void To(BGRepoGuiState state) => To(state, Pager.Page, field, parentEntity);

        public static void To(BGRepoGuiState state, int page, BGField field, BGEntity parentEntity)
        {
            state.DatabasePage = page;
            state.Nested = null;
            state.RRelationId = field.Id.ToString();
            state.RRelationMetaId = field.MetaId.ToString();
            state.RRelationOwnerMetaId = parentEntity.MetaId.ToString();
            state.RRelationOwnerEntityId = parentEntity.Id.ToString();
        }

        public static void Filter(List<BGEntity> list, BGAbstractRelationI relation, BGEntity parentEntity)
        {
            if (relation == null || parentEntity==null) return;
            var set = new HashSet<BGEntity>(relation.GetRelatedIn(parentEntity.Id) ?? new List<BGEntity>());
            for (var i = list.Count - 1; i >= 0; i--)
            {
                var bgEntity = list[i];
                if(!set.Contains(bgEntity)) list.RemoveAt(i);
            }
        }

        public static void OnHeaderDraw(BGTableEntities table, BGEntity parentEntity, BGTableEntities parentTable)
        {
            if (table.DisableNavigationButtons) return;
            var backTo = "Back to " + parentEntity.Meta.Name + "[" + parentEntity.Name + "]";

            if (GUILayout.Button(new GUIContent(backTo, BGBinaryResources.BGNavigateBack.Texture), BGStyle.ButtonBack, GUILayout.Height(BGEditorUtility.TableHeaderHeight)))
            {
                //what's this??
                // BGEntityNavigation.ClearForward(); 
                BGEditorUtility.ResetHotControl();
                BGEntityNavigation.AddForward(table);
                if (parentTable != null && table.Context.parentView != null)
                {
                    table.Context.parentView.Delegate = parentTable;
                    parentTable.Select(parentEntity);
                }
                else BGEntityNavigation.Navigate(BGEntityNavigation.GetPointer(parentEntity), BGEntityNavigation.EffectOrigin.Buttons);
            }
        }
        public static BGEntityNavigation.RowPointer CreatePointer(BGId topMetaId,BGField field, BGId currentEntityId, BGEntity parentEntity)
        {
            return new BGEntityNavigation.ReverseRelationPointer(topMetaId, field.MetaId, currentEntityId, parentEntity.MetaId, field.Id, parentEntity.Id);
        }
    }
}