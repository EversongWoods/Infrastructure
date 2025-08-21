/*
<copyright file="BGCalcGraphView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcGraphView : GraphView
    {
        private BGCalcSearchTreeProvider nodeSearchProvider;

        private readonly BGCalcGraphViewContext context;
        private readonly BGCalcGraph graph;
        private readonly BGCalcTypeCode resultCode;
        private BGCalcNodeViewStart startNode;
        private Vector2 localMousePosition;
        private bool noModelPropagation;

        public Vector2 LocalMousePosition => localMousePosition;

        public BGCalcGraph Graph => graph;

        public BGCalcNodeViewStart StartNode => startNode;

        public BGCalcTypeCode ResultCode => resultCode;

        public BGCalcGraphViewContext Context => context;

        public bool NoModelPropagation => noModelPropagation;

        public BGCalcSearchTreeProvider NodeSearchProvider
        {
            get
            {
                if (nodeSearchProvider != null) return nodeSearchProvider;
                nodeSearchProvider = BGCalcSearchTreeProvider.Get(context);
                nodeSearchProvider.OnSelect = (entry, ctx) =>
                {
                    if (BGEditorUtility.ShowInfo(graph.UnitsCount >= BGCalcGraph.MaxUnitsNumber, $"Max number of units={BGCalcGraph.MaxUnitsNumber} was already added")) return true;
                    var unit = ((BGCalcUnitDefinition)entry.userData).Create();
                    graph.AddUnit(unit);
                    var nodeView = BGCalcNodeViewFactory.Create(this, unit);

                    var windowRoot = BGCalcWindow.LastWindow.rootVisualElement;
                    var windowMousePosition = windowRoot.ChangeCoordinatesTo(windowRoot.parent, ctx.screenMousePosition - BGCalcWindow.LastWindow.position.position);
                    var graphMousePosition = nodeView.Graph.ToGraphCoordinates(windowMousePosition);

                    unit.Position = graphMousePosition;
                    nodeView.SetPosition(new Rect(graphMousePosition, Vector2.one));

                    AddElement(nodeView);

                    return true;
                };
                return nodeSearchProvider;
            }
        }

        public BGCalcGraphView(BGCalcGraphViewContext context)
        {
            this.context = context;
            graph = context.Graph;
            resultCode = context.ResultCode;
            graphViewChanged = GraphViewChanged;
            // deleteSelection = DeleteSelected;


            SetupZoom(0.05f, ContentZoomer.DefaultMaxScale);

            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
            this.AddManipulator(new ClickSelector());

            nodeCreationRequest = (c) => SearchWindow.Open(new SearchWindowContext(c.screenMousePosition), NodeSearchProvider);

            //add start mark (seems to require repaint on canvas move)
            // Add(new BGCalcGraphStartElement(this));
            /*
            var startGraphImage = new Image {image = BGBinaryResources.BGGraphStart.Texture};
            startGraphImage.style.position = Position.Absolute;
            startGraphImage.style.left = 0;
            startGraphImage.style.right = 0;
            startGraphImage.style.width = 200;
            startGraphImage.style.height = 100;
            Add(startGraphImage);
        */
            Build();

            //experiments #1
            var varsView = new BGCalcGraphOverlay(graph, this);
            varsView.BringToFront();
            Add(varsView);

            var copyPaste = new BGCalcCopyPaste(this);
            serializeGraphElements = copyPaste.Serialize;
            unserializeAndPaste = copyPaste.UnserializeAndPaste;

            //local mouse position for future use
            RegisterCallback<MouseDownEvent>(evt =>
            {
                localMousePosition = (evt.localMousePosition - new Vector2(viewTransform.position.x, viewTransform.position.y)) / scale;
            });
        }

        public void Build()
        {
            noModelPropagation = true;
            try
            {
                ClearNodes();
                var nodeViews = new List<BGCalcNodeView>();
                graph.ForEachUnit(unit =>
                {
                    var nodeView = AddNode(unit);
                    nodeViews.Add(nodeView);
                });

                ConnectNodes(nodeViews);
            }
            finally
            {
                noModelPropagation = false;
            }
        }

        public void ClearNodes()
        {
            var nodes = this.Query<BGCalcNodeView>().ToList();
            DeleteElements(nodes);
            var edges = this.Query<BGCalcEdgeView>().ToList();
            DeleteElements(edges);
        }

        public List<BGCalcEdgeView> ConnectNodes(List<BGCalcNodeView> nodeViews)
        {
            var result = new List<BGCalcEdgeView>();
            foreach (var nodeView in nodeViews)
            {
                var singlePorts = nodeView.FindPorts(portView => portView.Port.IsSingle);
                foreach (var singlePort in singlePorts)
                {
                    if (!singlePort.Port.IsConnected) continue;
                    var connectedPort = singlePort.Port.ConnectedPorts[0];
                    if (connectedPort == null) continue;
                    var connectedNode = FindNode(nodeV => nodeV.Unit == connectedPort.Unit);
                    var connectedPortView = connectedNode?.FindPort(pView => pView.Port == connectedPort);
                    if (connectedPortView == null) continue;
                    var edge = singlePort.ConnectGuiOnly(connectedPortView);
                    result.Add(edge);
                    AddElement(edge);
                }
            }

            return result;
        }

        public BGCalcNodeView AddNode(BGCalcUnitI unit)
        {
            var nodeView = BGCalcNodeViewFactory.Create(this, unit);
            if (nodeView.Unit == graph.StartUnit) startNode = (BGCalcNodeViewStart)nodeView;

            nodeView.SetPosition(new Rect(unit.Position, Vector2.one));
            AddElement(nodeView);
            return nodeView;
        }


        /*
        // Build the contextual menu shown when right clicking inside the graph view
        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            base.BuildContextualMenu(evt);

            /*
            var menuItems = evt.menu.MenuItems();
            var count = menuItems.Count;
            // var toRemove = new HashSet<string> { "Cut", "Copy", "Paste"/*, "Duplicate"#2# };
            for (var i = count - 1; i >= 0; i--)
            {
                var item = menuItems[i];
                if (!(item is DropdownMenuAction actionItem)) continue;
                if (!toRemove.Contains(actionItem.name)) continue;
                evt.menu.RemoveItemAt(i);
            }
        #1#
        }
        */

        public BGCalcNodeView FindNode(Predicate<BGCalcNodeView> filter)
        {
            var myNodes = nodes.ToList();
            foreach (var node in myNodes)
            {
                if (!(node is BGCalcNodeView nodeI)) continue;
                if (filter == null || filter(nodeI)) return nodeI;
            }

            return null;
        }

        private GraphViewChange GraphViewChanged(GraphViewChange graphViewChange)
        {
            if (noModelPropagation) return graphViewChange;
            if (graphViewChange.elementsToRemove != null && graphViewChange.elementsToRemove.Count > 0)
                Graph.Batch(() =>
                {
                    foreach (var toRemove in graphViewChange.elementsToRemove)
                    {
                        if (!(toRemove is BGCalcNodeView nodeView)) continue;
                        Graph.RemoveUnit(nodeView.Unit);
                    }
                });

            if (graphViewChange.movedElements != null && graphViewChange.movedElements.Count > 0)
                Graph.Batch(() =>
                {
                    foreach (var moved in graphViewChange.movedElements)
                    {
                        if (!(moved is BGCalcNodeView movedNode)) continue;

                        var pos = movedNode.GetPosition();
                        movedNode.Unit.Position = pos.position;
                    }
                });

            return graphViewChange;
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            var startPortView = startPort as BGCalcPortView;

            var result = ports.ToList().Where(p => p is BGCalcPortView portView && portView.CanConnectTo(startPortView)).ToList();

            return result;
        }

        public Vector2 ToGraphCoordinates(Vector2 position)
        {
            return contentViewContainer.WorldToLocal(position);
        }

        public Vector2 ToWorldCoordinates(Vector2 position)
        {
            return contentViewContainer.LocalToWorld(position);
        }

        public void Release()
        {
            var nodesToRelease = nodes.ToList();
            foreach (var n in nodesToRelease)
            {
                if (!(n is BGCalcNodeView nodeView)) continue;
                nodeView.Release();
            }
        }

        public Vector2 GetGraphMousePosition(Vector2 pos)
        {
            var windowRoot = BGCalcWindow.LastWindow.rootVisualElement;
            var windowMousePosition = windowRoot.ChangeCoordinatesTo(windowRoot.parent, pos - BGCalcWindow.LastWindow.position.position - new Vector2(0, 22));
            var graphMousePosition = ToGraphCoordinates(windowMousePosition);
            return graphMousePosition;
        }
    }
}