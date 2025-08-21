/*
<copyright file="BGMergeEntityChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeEntityChanged : BGMergeEntityA
    {
        protected BGMergeEntityChanged(BGMetaEntity meta, BGMetaEntity meta2, List<BGEntity> entities) : base(meta, meta2, entities)
        {
        }
    }

    public class BGMergeEntityChanged<T> : BGMergeEntityChanged
    {
        private readonly List<BGEntity> entities2;
        private readonly Dictionary<T, BGEntity> id2Entities2;
        private readonly Func<BGEntity, T> getKey;
        private readonly BGMergeEntityChangedFilter filter;
        private ChangesTable<T> table;
        protected Func<BGMetaEntity, BGField, BGField> getMatchingField;

        public override OperationEnum Operation => OperationEnum.Changed;

        public override string Details => Entities.Count + " entities changed";

        public override bool DisableApply
        {
            set
            {
                Init();
                table.DisableApply = value;
            }
        }

        public BGMergeEntityChanged(BGMetaEntity meta, BGMetaEntity meta2, List<BGEntity> entities, List<BGEntity> entities2, Func<BGEntity, T> getKey,
            BGMergeEntityChangedFilter filter = null) : base(meta,
            meta2, entities)
        {
            this.filter = filter;
            this.getKey = getKey;
            this.entities2 = entities2;
            id2Entities2 = BGMerger.Hash(entities2, getKey);
            Gui = OnGui;
        }

        private void OnGui(BGMergeTableContext context)
        {
            Init();
            var data = table.Provider();

            var id2Changes = new Dictionary<T, int>();
            if (data != null && data.Count > 0)
                foreach (var entity in data)
                {
                    var count = 0;
                    IterateMatchingFields(Meta, Meta2, (field, field2) =>
                    {
                        var e2 = BGUtil.Get(id2Entities2, getKey(entity));
                        if (!BGMerger.AreEqual(field, field2, entity, e2, filter)) count++;
                    }, getMatchingField);
                    id2Changes[getKey(entity)] = count;
                }

            table.onApplyNameProvider = entity =>
            {
                if (id2Changes.TryGetValue(getKey(entity), out var num)) return "Apply (" + num + ")";
                return "Apply";
            };
            table.TableContext = context;
            table.Gui();
        }

        private void Init()
        {
            if (table != null) return;
            table = new ChangesTable<T>(Meta, Meta2, Entities, getKey, id2Entities2, ApplyRow, ApplyField, getMatchingField, filter);
        }

        private void ApplyField(BGField field, BGField field2, BGEntity entity, BGEntity entity2)
        {
            if (filter != null && filter.IsIgnored(field.Id, entity.Id)) return;
            field.CopyValue(field2, entity2.Id, entity2.Index, entity.Id);
            field.FireValueChanged(entity);
            if (BGMerger.AreEqual(entity, entity2, null, filter)) Remove(entity, entity2);
        }

        private void ApplyRow(BGEntity entity, BGEntity entity2, bool fireEvent)
        {
            IterateMatchingFields(Meta, Meta2, (field, field2) =>
            {
                if (filter != null && filter.IsIgnored(field.Id, entity.Id)) return;
                field.CopyValue(field2, entity2.Id, entity2.Index, entity.Id);
            }, getMatchingField);
            Remove(entity, entity2);
            if (fireEvent) BGEditorUtility.FireAnyChangeAndMarkDirtyKeysAndIndexes(Meta.Repo);
        }

        private void Remove(BGEntity entity, BGEntity entity2)
        {
            Entities.Remove(entity);
            entities2.Remove(entity2);
            id2Entities2.Remove(getKey(entity2));
        }

        public override void Apply()
        {
            if (Entities == null || Entities.Count == 0) return;
            if (entities2 == null) return;
            if (Entities.Count != entities2.Count) return;

            for (var i = Entities.Count - 1; i >= 0; i--)
            {
                var entity = Entities[i];
                var entity2 = entities2[i];
                ApplyRow(entity, entity2, false);
            }

            BGEditorUtility.FireAnyChangeAndMarkDirtyKeysAndIndexes(Meta.Repo);
        }

        public class ChangesTable<T> : ReviewTable
        {
            private readonly BGMetaEntity meta2;
            private readonly Dictionary<T, BGEntity> id2Entities2;
            private readonly Action<BGEntity, BGEntity, bool> onApplyRow;
            private readonly Action<BGField, BGField, BGEntity, BGEntity> applyField;
            private readonly Func<BGEntity, T> getKey;
            private readonly Func<BGMetaEntity, BGField, BGField> getMatchingField;
            private readonly BGMergeEntityChangedFilter filter;

            protected override float DefaultWidth => 200;

            private bool disableApply;

            public override bool DisableApply
            {
                set
                {
                    base.DisableApply = value;
                    disableApply = value;
                }
            }

            public ChangesTable(BGMetaEntity meta,
                BGMetaEntity meta2,
                List<BGEntity> originalEntities,
                Func<BGEntity, T> getKey,
                Dictionary<T, BGEntity> id2Entities2,
                Action<BGEntity, BGEntity, bool> onApplyRow,
                Action<BGField, BGField, BGEntity, BGEntity> applyField,
                Func<BGMetaEntity, BGField, BGField> getMatchingField, BGMergeEntityChangedFilter filter)
                : base(meta, null, originalEntities)
            {
                this.meta2 = meta2;
                this.getKey = getKey;
                this.id2Entities2 = id2Entities2;
                this.onApplyRow = onApplyRow;
                this.applyField = applyField;
                this.getMatchingField = getMatchingField;
                this.filter = filter;

                OnApply = OnApplyRow;
            }

            private BGEntity GetMatching(BGEntity entity) => BGUtil.Get(id2Entities2, getKey(entity));

            private void OnApplyRow(BGEntity entity) => onApplyRow(entity, GetMatching(entity), true);

            protected override void ShowValue(BGField field, BGEntity entity, BGFieldViewContext context)
            {
                var manager = BGFieldManagerA.GetManager(field.GetType());
                var field2 = getMatchingField != null ? getMatchingField(meta2, field) : meta2.GetField(field.Id, false);
                var entity2 = GetMatching(entity);
                if (filter != null && filter.IsIgnored(field.Id, entity.Id))
                {
                    if (filter.IsConflict(field.Id, entity.Id))
                    {
                        TwoPaneView(EntityContext, field, entity, context, manager, field2, entity2, () =>
                        {
                            GUILayout.Label(new GUIContent("C", "This cell has conflicting values, you will need to resolve the conflict later"), BGStyle.CellLB,
                                GUILayout.Width(BGEditorUtility.MinRowHeight), GUILayout.Height(context.Height));
                            if (BGEditorUtility.EventIsRepaint) GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(), BGMergeOverlay.RedTexture, new Rect(0, 0, 1, 1));
                        });
                    }
                    else ShowEqual(field, entity, manager, context);
                }
                else
                {
                    var valuesEqual = BGMerger.AreEqual(field, field2, entity, entity2, filter);
                    if (valuesEqual) ShowEqual(field, entity, manager, context);
                    else
                    {
                        TwoPaneView(EntityContext, field, entity, context, manager, field2, entity2, () =>
                        {
                            var oldEnabled = GUI.enabled;
                            GUI.enabled = !disableApply;

                            if (GUILayout.Button("", BGStyle.ButtonMergeApply,
                                GUILayout.Width(BGEditorUtility.MinRowHeight), GUILayout.Height(context.Height))) applyField(field, field2, entity, GetMatching(entity));

                            GUI.enabled = oldEnabled;
                        });
                    }
                }
            }

            private void ShowEqual(BGField field, BGEntity entity, BGFieldManagerA manager, BGFieldViewContext context)
            {
                manager.Edit(EntityContext, field, entity, new BGFieldViewContext(context.Width - BGEditorUtility.MinRowHeight, context.Height, 0, 2));
                GUILayout.Label("", BGStyle.CellMergeEqual, new BGFieldViewContext(BGEditorUtility.MinRowHeight, context.Height, 0, 2).Options);
            }

            private static void TwoPaneView(BGEntityViewContext EntityContext, BGField field, BGEntity entity, BGFieldViewContext context, BGFieldManagerA manager, BGField field2, BGEntity entity2,
                Action showButton)
            {
                var fieldContext = new BGFieldViewContext((context.Width - BGEditorUtility.MinRowHeight) * .5f, context.Height, 0, 2);
                manager.Edit(EntityContext, field, entity, fieldContext);
                showButton();
                manager.Edit(EntityContext, field2, entity2, fieldContext);
            }

            protected override bool FieldsFilter(BGField field)
            {
                if (!base.FieldsFilter(field)) return false;
                var field2 = getMatchingField != null ? getMatchingField(meta2, field) : meta2.GetField(field.Id, false);
                if (field2 == null) return false;
                if (field.GetType() != field2.GetType()) return false;
                return true;
            }
        }
    }

    public interface BGMergeEntityChangedFilter
    {
        bool IsIgnored(BGId fieldId, BGId entityId);
        bool IsConflict(BGId fieldId, BGId entityId);
    }
}