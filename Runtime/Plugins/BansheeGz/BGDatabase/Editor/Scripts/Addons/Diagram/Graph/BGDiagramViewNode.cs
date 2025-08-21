/*
<copyright file="BGDiagramViewNode.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramViewNode : BGDiagramMetaNode
    {
        private readonly BGMetaView view;

        public BGMetaView View => view;

        public BGDiagramViewNode(BGMetaView view, bool isNew) : base(view.DelegateMeta, isNew)
        {
            this.view = view;
            title = (isNew ? "(NEW*) " : "") + $"{view.Name} [view]";
            
            //includes port
            outputContainer.Add(new BGDiagramPortViewOut(view));
            
            //incoming relations
            view.RelationsInbound.ForEach(relation =>
            {
                inputContainer.Add(new BGDiagramPortRelationIn(view.Id, relation));
            });
               
        }
    }
}