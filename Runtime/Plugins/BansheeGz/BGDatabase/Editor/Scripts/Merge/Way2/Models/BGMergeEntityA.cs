/*
<copyright file="BGMergeEntityA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeEntityA : BGMergeModelA
    {
        private readonly BGMetaEntity meta;
        private readonly BGMetaEntity meta2;
        private readonly List<BGEntity> entities;

        public BGMetaEntity Meta => meta;

        public BGMetaEntity Meta2 => meta2;

        public List<BGEntity> Entities => entities;

        public override SourceEnum Source => SourceEnum.Entities;

        public override string SourceName => string.Equals(meta.Name, meta2.Name) ? meta.Name : meta.Name + " (" + meta2.Name + ")";

        public override string SourceId => Meta.Id.ToString();

        public override int Order => 30;

        protected BGMergeEntityA(BGMetaEntity meta, BGMetaEntity meta2, List<BGEntity> entities) : base(meta.Repo, meta2.Repo)
        {
            this.meta = meta;
            this.meta2 = meta2;
            this.entities = entities;
        }

        public static void IterateMatchingFields(BGMetaEntity meta, BGMetaEntity meta2, Action<BGField, BGField> action, Func<BGMetaEntity, BGField, BGField> getMatchingField)
        {
            meta.ForEachField(field =>
            {
                var field2 = getMatchingField != null ? getMatchingField(meta2, field) : meta2.GetField(field.Id, false);
                if (field2 == null) return;
                if (field.GetType() != field2.GetType()) return;
                action(field, field2);
            });
        }

        public class ReviewTable : BGTableView<BGEntity>
        {
            private readonly BGColumnWidthHandler<BGId, BGEntity> columnWidthHandler;
            private readonly BGPager<BGEntity> pager;
            private readonly BGMetaEntity meta;
            protected readonly List<BGEntity> originalEntities;
            private Action<BGEntity> onApply;
            public Func<BGEntity, string> onApplyNameProvider;
            private readonly BGEntityViewContext entityContext = new BGEntityViewContext(BGEntityViewContext.ModeEnum.Table, null);
            private BGEditorUtility.EditorFloatingEffect effect;
            private BGEditorUtility.EditorFloatingEffect Effect
            {
                get
                {
                    if (effect != null) return effect;
                    effect = new BGEditorUtility.EditorFloatingEffect(BGRepoWindow.Instance, "Id is copied!");
                    return effect;
                }
            }

            public BGMergeTableContext TableContext;

            private bool disableApply;
            private Vector2 mousePos;

            public virtual bool DisableApply
            {
                set
                {
                    disableApply = value;
                    if (value)
                    {
                        var column = FindColumn(c => c.Name == "Apply");
                        if (column != null) Delete(column);
                    }
                }
            }

            public BGEntityViewContext EntityContext => entityContext;

            public BGMetaEntity Meta => meta;

            protected Action<BGEntity> OnApply
            {
                get => onApply;
                set => onApply = value;
            }

            protected virtual float DefaultWidth => 100;

            public ReviewTable(BGMetaEntity meta, Action<BGEntity> onApply, List<BGEntity> originalEntities) : base($"[{meta.Name}] entities", null)
            {
                this.meta = meta;
                this.onApply = onApply;
                this.originalEntities = originalEntities;

                columnWidthHandler = new BGColumnWidthHandler<BGId, BGEntity>(DefaultWidth);

                pager = new BGPager<BGEntity>(() => originalEntities.Count);


                Provider = () => pager.Filter(originalEntities);
                HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 4;
                Provider();
            }

            public override void Gui()
            {
                mousePos = Event.current.mousePosition;
                if (ColumnCount == 0) AddColumns();
                base.Gui();
                Effect.Process();
            }

            protected override void OnHeaderDraw() => TableContext?.Header?.Invoke();

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
                {
                    pager.Gui();
                    GUILayout.FlexibleSpace();
                });
            }

            private void AddColumns()
            {
                Clear();

                if (!disableApply)
                {
                    var applyColumn = NewColumn("Apply", BGId.NewId, 80);
                    applyColumn.Gui = (entity, context) =>
                    {
                        if (!GUILayout.Button(onApplyNameProvider == null ? "Apply" : onApplyNameProvider(entity), BGStyle.CellButtonLB, context.Options)) return;
                        onApply(entity);
                        GUIUtility.ExitGUI();
                    };
                    Add(applyColumn);
                }

                var idColumn = NewColumn("Id", BGId.NewId, 80);
                idColumn.Gui = (entity, context) =>
                {
                    if (!GUILayout.Button(entity.Id.ToString(), BGStyle.CellButtonLB, context.Options)) return;
                    BGEditorUtility.CopyToClipboard(entity.Id.ToString());
                    Effect.Start(mousePos);
                };

                Add(idColumn);

                meta.ForEachField(field =>
                {
                    var column = NewColumn(field.Name, field.Id);
                    column.Gui = (entity, context) =>
                    {
                        using (BGUsingEditor.DisableGUI(true))
                        {
                            ShowValue(field, entity, context);
                        }
                    };
                    Add(column);
                }, FieldsFilter);
            }

            protected virtual void ShowValue(BGField field, BGEntity entity, BGFieldViewContext context) => BGFieldManagerA.GetManager(field.GetType()).Edit(entityContext, field, entity, context);

            protected virtual bool FieldsFilter(BGField field) => !(field is BGFieldNested);

            private Column NewColumn(string name, BGId id, int defaultWidth = 0) => columnWidthHandler.Bind(new Column(name), id, defaultWidth);
        }
    }
}