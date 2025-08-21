/*
<copyright file="BGDiagramGraph.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramGraph : GraphView
    {
        private const int AverageLetterWidth = 8;
        private static int PortHeight => BGEditorUtility.MinRowHeight;

        private readonly BGAddonDiagram addon;
        private bool noModelPropagation;
        private MiniMap miniMap;
        private readonly BGDiagramGraphOverlay overlay;

        public BGDiagramGraph(BGAddonDiagram addon)
        {
            this.addon = addon;
            noModelPropagation = true;
            graphViewChanged = GraphViewChanged;
            // deleteSelection = DeleteSelected;


            SetupZoom(0.05f, ContentZoomer.DefaultMaxScale);

            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
            this.AddManipulator(new ClickSelector());

            Build();

           
            //overlay
            var overlay = new BGDiagramGraphOverlay(this);
            overlay.BringToFront();
            Add(overlay);

            noModelPropagation = false;
        }

        public BGDiagramMetaNode GetMetaNode(BGId metaId) => contentContainer.Q<BGDiagramMetaNode>(metaId.ToString());

        public List<BGDiagramMetaNode> MetaViews => contentContainer.Query<BGDiagramMetaNode>().ToList();

        public void Build()
        {
            ClearNodes();
            var nodeViews = new List<BGDiagramMetaNode>();
            var maxY = 0f;
            var newViews = new List<BGDiagramMetaNode>();
            addon.Repo.ForEachMeta(meta => AddNode(addon, meta, ref maxY, nodeViews, newViews, isNew => AddNode(meta, isNew)));
            addon.Repo.ForEachView(view =>
            {
                var node = AddNode(addon, view, ref maxY, nodeViews, newViews, isNew => AddNode(view, isNew));
                ConnectView((BGDiagramViewNode)node);
            });

            //connect
            ConnectNodes(nodeViews);

            //align new nodes
            AlignNewNodes(newViews, maxY + 10);
        }

        private static BGDiagramMetaNode AddNode<T>(
            BGAddonDiagram addon,
            T meta,
            ref float maxY,
            List<BGDiagramMetaNode> nodeViews,
            List<BGDiagramMetaNode> newViews,
            Func<bool, BGDiagramMetaNode> newNode) where T : BGMetaObject
        {
            var data = addon.Get(meta.Id);
            var nodeView = newNode(data == null);
            nodeViews.Add(nodeView);

            if (data != null)
            {
                nodeView.SetPosition(new Rect(new Vector2(data.X, data.Y), Vector2.one));
                var nodeMaxY = data.Y + GetNodeHeight(nodeView.InPorts, nodeView.OutPorts);
                if (nodeMaxY > maxY) maxY = nodeMaxY;
            }
            else newViews.Add(nodeView);

            return nodeView;
        }


        private void ConnectView(BGDiagramViewNode node)
        {
            var metaIds = node.View.Mappings.IncludedMetas;
            if (metaIds == null || metaIds.Length==0) return;
            foreach (var metaId in metaIds)
            {
                var metaNode = GetMetaNode(metaId);
                if(metaNode==null) continue;

                var viewOutPort = node.FindOutPort<BGDiagramPortViewOut>(BGDiagramPortViewOut.GetPortName(node.View));
                var viewInPort = metaNode.FindInPort<BGDiagramPortViewIn>(BGDiagramPortViewIn.GetPortName(node.View, metaNode.Meta));
                var edge = viewOutPort.ConnectTo<BGDiagramEdge>(viewInPort);
                AddElement(edge);
            }
        }


        private BGDiagramMetaNode AddNode(BGMetaEntity meta, bool isNew)
        {
            var node = new BGDiagramMetaNode(meta, isNew);
            AddElement(node);
            return node;
        }

        private BGDiagramViewNode AddNode(BGMetaView view, bool isNew)
        {
            var node = new BGDiagramViewNode(view, isNew);
            AddElement(node);
            return node;
        }

        public void ClearNodes()
        {
            var nodes = this.Query<BGDiagramMetaNode>().ToList();
            DeleteElements(nodes);
            var edges = this.Query<BGDiagramEdge>().ToList();
            DeleteElements(edges);
        }

        public void ConnectNodes(List<BGDiagramMetaNode> nodes)
        {
            foreach (var node in nodes)
            {
                var relations = node.Meta.FindFields(null, field => field is BGAbstractRelationI rel && !BGDiagramMetaNode.IsNestedServiceRelation(rel));
                foreach (var relation in relations)
                {
                    //out port
                    var outPort = node.FindOutPort<BGDiagramPortRelationOut>(BGDiagramPortRelationOut.GetPortName(relation));

                    switch (relation)
                    {
                        case BGFieldViewRelationI viewRelation:
                        {
                            var viewNode = (BGDiagramViewNode)GetMetaNode(viewRelation.ViewId);
                            var inPort = viewNode.FindInPort<BGDiagramPortRelationIn>(BGDiagramPortRelationIn.GetPortName(viewNode.View.Id, relation));
                            var edge = outPort.ConnectTo<BGDiagramEdge>(inPort);
                            AddElement(edge);
                            break;
                        }
                        case BGRelationI stRelation:
                        {
                            //in port
                            var relatedMetaNode = GetMetaNode(stRelation.RelatedMeta.Id);
                            var inPort = relatedMetaNode.FindInPort<BGDiagramPortRelationIn>(BGDiagramPortRelationIn.GetPortName(relatedMetaNode.Meta.Id, relation));
                            var edge = outPort.ConnectTo<BGDiagramEdge>(inPort);
                            AddElement(edge);
                            // if (stRelation is BGFieldNested) edge.Role = BGDiagramEdge.RoleEnum.Nested;
                            break;
                        }
                        case BGManyTablesRelationI mtRelation:
                        {
                            //in ports
                            var relatedMetas = mtRelation.RelatedMetas;
                            foreach (var meta in relatedMetas)
                            {
                                var relatedMetaView = GetMetaNode(meta.Id);
                                var inPort = relatedMetaView.FindInPort<BGDiagramPortRelationIn>(BGDiagramPortRelationIn.GetPortName(meta.Id, relation));
                                var edge = outPort.ConnectTo<BGDiagramEdge>(inPort);
                                AddElement(edge);
                            }
                            break;
                        }
                    }
                }
            }
        }

        public void AddMiniMap()
        {
            if (miniMap != null) return;
            miniMap = new MiniMap()
            {
                anchored = true,
            };
            miniMap.SetPosition(new Rect(0, 0, 200, 200));
            Add(miniMap);
        }

        public void RemoveMiniMap()
        {
            if (miniMap == null) return;
            Remove(miniMap);
            miniMap = null;
        }

        public void Release()
        {
            RemoveMiniMap();
        }

        private GraphViewChange GraphViewChanged(GraphViewChange graphViewChange)
        {
            if (noModelPropagation) return graphViewChange;
            addon.Clear();
            var nodes = MetaViews;
            if (nodes != null)
            {
                foreach (var node in nodes)
                {
                    var metaData = addon.Ensure(node.MetaId);
                    var pos = node.GetPosition();
                    metaData.X = pos.x;
                    metaData.Y = pos.y;
                }
            }

            return graphViewChange;
        }

        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
        }

        protected override bool canCopySelection => false;
        protected override bool canCutSelection => false;
        protected override bool canPaste => false;
        protected override bool canDuplicateSelection => false;
        protected override bool canDeleteSelection => false;


        private static float GetMaxWidth<T>(List<T> elements) where T : BGDiagramPortI
        {
            var maxWidth = 0f;
            foreach (var element in elements)
            {
                // var width = element.resolvedStyle.width; // <- does not work before layout I guess
                var width = element.Caption.Length * AverageLetterWidth;
                if (width > maxWidth) maxWidth = width;
            }

            return maxWidth;
        }

        private static void AlignNewNodes(List<BGDiagramMetaNode> newViews, float baseHeight)
        {
            var index = 0;
            while (index < newViews.Count)
            {
                var rowHeight = 0f;
                var currentHeight = baseHeight;
                for (var i = 0; index < newViews.Count; i++)
                {
                    currentHeight += rowHeight + (i == 0 ? 0 : 10);
                    rowHeight = 0f;
                    var currentWidth = 0f;
                    for (var j = 0; j < 5 && index < newViews.Count; j++)
                    {
                        var node = newViews[index];
                        node.SetPosition(new Rect(new Vector2(currentWidth, currentHeight), Vector2.one));
                        var inPorts = node.InPorts;
                        var outPorts = node.OutPorts;

                        //width
                        var maxInWidth = GetMaxWidth(inPorts);
                        var maxOutWidth = GetMaxWidth(outPorts);
                        var width = Mathf.Max((maxInWidth > 0 ? maxInWidth + 20 : 0) + maxOutWidth, (node.title.Length + 10) * AverageLetterWidth) + 5;
                        currentWidth += width;

                        //height
                        var height = GetNodeHeight(inPorts, outPorts);
                        if (rowHeight < height) rowHeight = height;

                        //move to the next element
                        index++;
                    }
                }
            }
        }

        private static int GetNodeHeight(List<BGDiagramPortI> inPorts, List<BGDiagramPortI> outPorts)
        {
            var fieldsCount = Mathf.Max(inPorts.Count, outPorts.Count);
            //port heights + title
            var height = fieldsCount * PortHeight + 42;
            return height;
        }
    }
}