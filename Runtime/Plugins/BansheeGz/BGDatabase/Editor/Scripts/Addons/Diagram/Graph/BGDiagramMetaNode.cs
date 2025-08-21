/*
<copyright file="BGDiagramMetaNode.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramMetaNode : Node
    {
        public const int MaxFields = 10;
        private readonly BGMetaEntity meta;
        public BGId MetaId => meta.Id;

        public BGMetaEntity Meta => meta;

        public List<BGDiagramPortI> InPorts => FindPorts(inputContainer);
        public List<BGDiagramPortI> OutPorts => FindPorts(outputContainer);

        public BGDiagramMetaNode(BGMetaEntity meta, bool isNew)
        {
            this.meta = meta;

            var descriptor = BGUtil.GetAttribute<BGAttribute>(meta.GetType(), true);
            var metaType = descriptor == null || string.IsNullOrEmpty(descriptor.Name) ? "custom" : descriptor.Name;
            title = (isNew ? "(NEW*) " : "") + $"{meta.Name} [{metaType}]";
            name = meta.Id.ToString();

            //fields
            var fields = meta.FindFields(null, field => !(field is BGAbstractRelationI));
            for (var i = 0; i < fields.Count && i < MaxFields; i++) outputContainer.Add(new BGDiagramField(fields[i]));
            if (fields.Count > MaxFields) outputContainer.Add(new BGDiagramMoreFields(meta, fields));
            //relations
            meta.ForEachField(field =>
            {
                outputContainer.Add(new BGDiagramPortRelationOut((BGAbstractRelationI)field));
            }, field => field is BGAbstractRelationI rel && !IsNestedServiceRelation(rel));

            //incoming relations
            meta.RelationsInbound.ForEach(relation =>
            {
                //filter out nested service relation
                if (IsNestedServiceRelation(relation) || relation is BGFieldViewRelationI) return;
                inputContainer.Add(new BGDiagramPortRelationIn(MetaId, relation));
            });
            
            //views
            meta.Repo.ForEachView(view =>
            {
                inputContainer.Add(new BGDiagramPortViewIn(view, meta));
            }, view => view.Mappings.IsIncluded(meta.Id));
        }

        public T FindInPort<T>(string name) where T : VisualElement, BGDiagramPortI => FindPort<T>(inputContainer, name);
        public T FindOutPort<T>(string name) where T : VisualElement, BGDiagramPortI => FindPort<T>(outputContainer, name);
        private T FindPort<T>(VisualElement container, string name) where T : VisualElement, BGDiagramPortI => container.Q<T>(name);

        private List<BGDiagramPortI> FindPorts(VisualElement container, Predicate<BGDiagramPortI> filter = null)
        {
            var result = new List<BGDiagramPortI>();
            for (var i = 0; i < container.childCount; i++)
            {
                var child = container[i];
                if (!(child is BGDiagramPortI port)) continue;
                if (filter != null && !filter(port)) continue;
                result.Add(port);
            }

            return result;
        }

        
        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
        }
        
        public static bool IsNestedServiceRelation(BGAbstractRelationI relation) => relation is BGFieldRelationSingleContract rel && rel.Meta is BGMetaNestedContract nested && nested.OwnerRelationId == rel.Id;
    }
}