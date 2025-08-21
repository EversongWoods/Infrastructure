/*
<copyright file="BGColumnReverseRelation.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGReverseRelationColumn : BGTableView<BGEntity>.Column, BGEntitiesColumnI
    {
        private readonly BGTableEntityRowHighlighter rowHighLighter;
        private readonly BGField field;
        private readonly BGAbstractRelationI relation;
        private readonly BGEntityViewContext context;
        private readonly BGMetaEntity targetMeta;

        public BGId FieldId => field.Id;
        public string ColumnId { get; }

        public BGReverseRelationColumn(BGMetaEntity targetMeta, BGField field, BGEntityViewContext entityContext, BGTableEntityRowHighlighter rowHighLighter)
            : base(field.FullName + " \u21D2")
        {
            this.targetMeta = targetMeta;
            this.rowHighLighter = rowHighLighter;
            this.field = field;
            this.context = entityContext;
            this.relation = (BGAbstractRelationI)field;
            ColumnId = GetColumnId(field); 
            UseGuiMethod = true;
            Tooltip = () => "Incoming relation " + field.FullName;
            // GetWidth = () => 100;
            BGColumnsProvider.AssignColumnWidthHandlers(this, targetMeta, field.Id);
        }


        public override void OnGui(BGEntity entity, BGFieldViewContext fieldContext)
        {
            var related = relation.GetRelatedIn(entity.Id);
            var isEmpty = related == null || related.Count == 0;

            // var nameField = BGFieldManagerRelationA.GetNameField(field.Meta);
            // var text = BGEditorUtility.GetButtonText(related, e => nameField[e.Index]);
            var text = BGFieldManagerNested.GetButtonText(related);

            if (GUILayout.Button(text, BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, !isEmpty), fieldContext.Options))
            {
                context.SetLastEditRequestEntityId(entity.Id, field.Id);
                BGEditorUtility.ResetHotControl();

                //navigation
                if (!BGEntityNavigation.IgnoreNavigation)
                {
                    BGEntityNavigation.ClearForward();
                    if (context.parentView?.Delegate is BGTableEntities table) BGEntityNavigation.AddBack(table.CreatePointer());
                    else BGEntityNavigation.AddBack(entity.MetaId, entity.Id);
                }

                if (context.parentView != null)
                {
                    context.parentView.Delegate = GetRelationTable(relation, entity, context.parentView);
                }
                else
                {
                    BGFieldManagerNested.ShowPopup("Related entities", context.Mode, (popup, newContext) =>
                    {
                        var table = GetTable(relation, entity, null, field.MetaId, newContext, popup);
                        table.DisableNavigationButtons = true;
                        return table;
                    });
                }
            }

            rowHighLighter?.FieldPostProcess(entity, fieldContext, this);
        }

        public static string GetColumnId(BGField field) => field.MetaId.ToString() + field.Id;

        public static List<BGField> GetReverseRelations(BGMetaEntity meta, Predicate<BGField> filter = null)
        {
            var result = new List<BGField>();
            var inRelations = meta.RelationsInbound;
            foreach (var relation in inRelations)
            {
                var field = (BGField)relation;
                if (field is BGFieldNested) continue;
                if (field.Meta.System || !string.IsNullOrEmpty(field.Meta.Addon)) continue;
                if (!(field.Meta is BGMetaRowContract) && !(field.Meta is BGMetaNestedContract)) continue;
                if (field is BGFieldRelationSingleContract rel && BGMetaNested.IsNestedRelation(rel)) continue;
                if (filter != null && !filter(field)) continue;
                result.Add(field);
            }

            return result;
        }

        public static BGTableEntities GetRelationTable(BGAbstractRelationI relation, BGEntity entity, BGViewWithDelegate parentView)
        {
            var topMetaId = entity.Meta.Id;
            if (parentView?.Delegate is BGReverseRelationRowTable rowTable) topMetaId = rowTable.TopMetaId;
            else if (parentView?.Delegate is BGReverseRelationNestedTable nestedTable) topMetaId = nestedTable.TopMetaId;

            var entityViewContext = new BGEntityViewContext(BGEntityViewContext.ModeEnum.Table, null, parentView);
            var parentTable = parentView?.Delegate as BGTableEntities;
            var table = GetTable(relation, entity, parentTable,  topMetaId, entityViewContext, parentTable?.Window);
            table.ViewportSizeProvider = parentTable?.ViewportSizeProvider;
            // table.DisableNavigationButtons = parentTable?.DisableNavigationButtons ?? false;

            table.MarkDataDirty();
            table.AssignToContext();
            return table;
        }

        private static BGTableEntities GetTable(BGAbstractRelationI relation, BGEntity entity, BGTableEntities parentTable, BGId topMetaId, BGEntityViewContext context, EditorWindow window)
        {
            var field = (BGField)relation;
            BGTableEntities table;
            switch (field.Meta)
            {
                case BGMetaRowContract _:
                    table = new BGReverseRelationRowTable(topMetaId, relation, context, entity, parentTable, window);
                    break;
                case BGMetaNestedContract _:
                    table = new BGReverseRelationNestedTable(topMetaId, relation, context, entity, parentTable, window);
                    break;
                default:
                    throw new Exception($"Unsupported meta type {field.Meta.GetType().FullName}");
            }

            return table;
        }
    }
}