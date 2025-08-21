/*
<copyright file="BGMergeConflictEntitiesChanged.cs" company="Origine">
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
    public class BGMergeConflictEntitiesChanged : BGMergeConflictA
    {
        public override string Value0 => "";
        public override string Value1 => "";
        public override string Value2 => "";
        public override string Object => "Meta[" + m1.Name + "]";
        private ChangesTable table;

        private readonly BGMetaEntity m0;
        private readonly BGMetaEntity m1;
        private readonly BGMetaEntity m2;
        private readonly Dictionary<Tuple<BGId, BGId>, BGMergeConflictEntityChanged> fieldIdEntityId2Conflict = new Dictionary<Tuple<BGId, BGId>, BGMergeConflictEntityChanged>();

        public override string Details => $"View rows [{fieldIdEntityId2Conflict.Count}]";

        public int Count => fieldIdEntityId2Conflict.Count;
        public ICollection<BGMergeConflictEntityChanged> Conflicts => fieldIdEntityId2Conflict.Values;

        public void Add(BGMergeConflictEntityChanged conflict) => fieldIdEntityId2Conflict[Tuple.Create(conflict.Field1.Id, conflict.Entity1.Id)] = conflict;

        public bool IsConflict(BGId fieldId, BGId entityId) => fieldIdEntityId2Conflict.ContainsKey(Tuple.Create<BGId, BGId>(fieldId, entityId));
        public BGMergeConflictEntityChanged GetConflict(BGId fieldId, BGId entityId) => BGUtil.Get(fieldIdEntityId2Conflict, Tuple.Create(fieldId, entityId));


        public BGMergeConflictEntitiesChanged(BGMetaEntity m0, BGMetaEntity m1, BGMetaEntity m2) : base(BGMergeModelA.SourceEnum.Entities)
        {
            this.m0 = m0;
            this.m1 = m1;
            this.m2 = m2;
            Gui = OnGui;
        }

        private void OnGui(BGMergeTableContext tableContext)
        {
            if (table == null)
                table = new ChangesTable(m0, m1, m2, null, this)
                {
                    name = $"Meta[{m1.Name}] conflicts"
                };

            table.TableContext = tableContext;
            table.Gui();
        }

        public override void Resolve(bool value)
        {
            base.Resolve(value);
            foreach (var conflict in fieldIdEntityId2Conflict.Values) conflict.Resolve(value);
        }

        public override bool IsResolved => fieldIdEntityId2Conflict.Values.All(conflict => conflict.IsResolved);
        public override int UnresolvedCount => fieldIdEntityId2Conflict.Values.Count(conflict => !conflict.IsResolved);

        public override void Apply()
        {
            foreach (var conflict in fieldIdEntityId2Conflict.Values) conflict.Apply();
        }

        public override void ApplyInternal() => throw new NotImplementedException();

        public class ChangesTable : BGMergeEntityA.ReviewTable
        {
            private readonly BGMetaEntity meta0;
            private readonly BGMetaEntity meta2;
            private readonly Dictionary<BGId, BGEntity> id2Entities2;
            private readonly Dictionary<BGId, BGEntity> id2Entities0;
            private readonly Func<BGMetaEntity, BGField, BGField> getMatchingField;
            private readonly BGMergeConflictEntitiesChanged model;

            protected override float DefaultWidth => 200;

            public ChangesTable(BGMetaEntity meta0,
                BGMetaEntity meta,
                BGMetaEntity meta2,
                Func<BGMetaEntity, BGField, BGField> getMatchingField,
                BGMergeConflictEntitiesChanged model
            ) : base(meta, null, new List<BGEntity>())
            {
                this.meta0 = meta0;
                this.meta2 = meta2;
                this.getMatchingField = getMatchingField;
                this.model = model;
                DisableApply = true;

                var entities = model.Conflicts.Select(changed => changed.Entity1).Distinct();
                originalEntities.AddRange(entities);

                id2Entities2 = new Dictionary<BGId, BGEntity>();
                id2Entities0 = new Dictionary<BGId, BGEntity>();
                foreach (var conflict in model.Conflicts)
                {
                    id2Entities2[conflict.Entity2.Id] = conflict.Entity2;
                    if (conflict.Entity0 != null) id2Entities0[conflict.Entity0.Id] = conflict.Entity0;
                }

                Provider();
            }

            protected override void OnHeaderDraw()
            {
                base.OnHeaderDraw();
                if (GUILayout.Button("Help", BGStyle.Button, GUILayout.Height(BGEditorUtility.TableHeaderHeight)))
                    BGEditorUtility.ShowInfo("Use 'u' buttons to resolve conflicts (db#0 value to the left, db#1 and db#2 values to the right)");

                if (GUILayout.Button("Tools", BGStyle.Button, GUILayout.Height(BGEditorUtility.TableHeaderHeight)))
                {
                    var menu = new GenericMenu();
                    menu.AddItem(new GUIContent("Resolve all with DB #1 value"), false, data =>
                    {
                        foreach (var conflict in model.Conflicts) conflict.Resolve(false);
                    }, null);
                    menu.AddItem(new GUIContent("Resolve all with DB #2 value"), false, data =>
                    {
                        foreach (var conflict in model.Conflicts) conflict.Resolve(true);
                    }, null);
                    menu.ShowAsContext();
                }
            }

            protected override void ShowValue(BGField field, BGEntity entity, BGFieldViewContext context)
            {
                var manager = BGFieldManagerA.GetManager(field.GetType());
                var field2 = getMatchingField != null ? getMatchingField(meta2, field) : meta2.GetField(field.Id, false);
                var entity2 = GetMatching(id2Entities2, entity);
                var field0 = meta0 == null ? null :
                    getMatchingField != null
                        ? getMatchingField(meta0, field)
                        : meta0.GetField(field.Id, false);
                var entity0 = GetMatching(id2Entities0, entity);

                var conflict = model.GetConflict(field.Id, entity.Id);
                if (conflict == null) manager.Edit(EntityContext, field, entity, context);
                else
                {
                    var field0Context = new BGFieldViewContext(context.Width * .3333f, context.Height, 0, 2);
                    if (field0 == null || entity0 == null) GUILayout.Label("N/A", BGStyle.CellLB, field0Context.Options);
                    else manager.Edit(EntityContext, field0, entity0, field0Context);

                    
                    var fieldContext = new BGFieldViewContext(context.Width * .3333f - BGEditorUtility.MinRowHeight, context.Height, 0, 2);
                    manager.Edit(EntityContext, field, entity, fieldContext);
                    Highlight(conflict, field.ToString(entity.Index), true);
                    manager.Edit(EntityContext, field2, entity2, fieldContext);
                    Highlight(conflict, field2.ToString(entity2.Index),false);
                }
            }

            private static void Highlight(BGMergeConflictEntityChanged conflict, string value, bool first)
            {
                var fieldRect = GUILayoutUtility.GetLastRect();
                GUI.enabled = !conflict.IsResolved || !(conflict.ResolvingValue.Value ^ first);
                if (GUILayout.Button(new GUIContent("u", value ?? ""), BGStyle.CellButtonLB, BGEditorUtility.OptionsMinRect)) conflict.Resolve(!first);
                GUI.enabled = false;

                if (BGEditorUtility.EventIsRepaint)
                {
                    if (!conflict.IsResolved) GUI.DrawTextureWithTexCoords(fieldRect, BGMergeOverlay.RedTexture, new Rect(0, 0, 1, 1));
                    else if (first && !conflict.ResolvingValue.Value || !first && conflict.ResolvingValue.Value)
                        GUI.DrawTextureWithTexCoords(fieldRect, BGMergeOverlay.GreenTexture, new Rect(0, 0, 1, 1));
                }
            }

            private static BGEntity GetMatching(Dictionary<BGId, BGEntity> id2Entities, BGEntity entity) => BGUtil.Get(id2Entities, entity.Id);


            protected override bool FieldsFilter(BGField field)
            {
                if (!base.FieldsFilter(field)) return false;
                var field2 = getMatchingField != null ? getMatchingField(meta2, field) : meta2.GetField(field.Id, false);
                if (field2 == null) return false;
                if (!BGReplacementUtils.AreFieldTypesEqual(field, field2)) return false;
                return true;
            }
        }
    }
}