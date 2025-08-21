/*
<copyright file="BGReverseRelationNestedTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGReverseRelationNestedTable : BGTableNested
    {
        private readonly BGAbstractRelationI relation;
        private readonly BGEntity parentEntity;
        private readonly BGField field;
        private readonly BGTableEntities parentTable;
        private readonly BGId topMetaId;
        private readonly BGMetaNestedContract nestedMeta;

        public BGId TopMetaId => topMetaId;

        public BGReverseRelationNestedTable(BGId topMetaId, BGAbstractRelationI relation, BGEntityViewContext context, BGEntity parentEntity, BGTableEntities parentTable, EditorWindow window)
            : base(context, null, ((BGMetaNestedContract)((BGField)relation).Meta).OwnerRelation, null, window)
        {
            this.topMetaId = topMetaId;
            this.relation = relation;
            this.field = (BGField)relation;
            this.parentEntity = parentEntity;
            this.parentTable = parentTable;
            nestedMeta = (BGMetaNestedContract)((BGField)relation).Meta;

            BatchNotAllowed = true;
            // AddingDisabled = true;
        }

        public override void Filter(List<BGEntity> list) => BGReverseRelationRowTable.Filter(list, relation, parentEntity);

        //add entity action!!! <- what this means?

        public override void OnHeaderDraw() => BGReverseRelationRowTable.OnHeaderDraw(this, parentEntity, parentTable);

        public override BGEntityNavigation.RowPointer CreatePointer() => BGReverseRelationRowTable.CreatePointer(topMetaId, field, LastEditRequestEntityId, parentEntity);
        public override void To(BGRepoGuiState state) => BGReverseRelationRowTable.To(state, Pager.Page, field, parentEntity);

        public override void AddEntity()
        {
            var manager = BGMetaManagerA.GetManager(nestedMeta.Owner.GetType());
            var choser = manager.GetEntityChoser(nestedMeta.Owner);
            var closeRequested = false;
            choser.OnSelect = e =>
            {
                closeRequested = true;
                if (e == null) return;
                field.Meta.NewEntity(new BGMetaEntity.NewEntityContext(newEntity =>
                {
                    newEntity.Name = BGEditorUtility.GenerateEntityName(newEntity.Meta);
                    field.SetValue(newEntity.Index, parentEntity);
                    nestedMeta.OwnerRelation.SetValue(newEntity.Index, e);
                }));
            };
            var window = BGPopup2.GetPopup($"Select the owner for new entity",  popup =>
            {
                choser.Gui();
                if (closeRequested) popup.Close();
            }, null, w => BGEditorUtility.SaveWindowPosition(w, BGEditorPrefs.WindowPositionRelationSingleKey));
            window.ShowAsDropDown(new Rect(GUIUtility.GUIToScreenPoint(Event.current.mousePosition), new Vector2(2, 2)), new Vector2(550,500));
        }
    }
}