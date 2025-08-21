/*
<copyright file="BGCalcPortView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using PORT = UnityEditor.Experimental.GraphView.Port;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcPortView : PORT, IEdgeConnectorListener
    {
        private readonly BGCalcPortI port;
        private readonly BGCalcNodeView nodeView;
        private readonly VisualElement defaultValueControl;


        private bool noModelPropagation;

        public bool NoModelPropagation => noModelPropagation || nodeView.Graph.NoModelPropagation;

        public BGCalcPortI Port => port;

        public BGCalcPortView(BGCalcNodeView nodeView, BGCalcPortI port) : base(
            Orientation.Horizontal, port.PortType == BGCalcPortTypeEnum.ControlIn || port.PortType == BGCalcPortTypeEnum.ValueIn ? Direction.Input : Direction.Output,
            port.IsSingle ? Capacity.Single : Capacity.Multi, port.Type)
        {
            this.nodeView = nodeView;
            this.port = port;

            //name
            var nameForPort = port.Name;
            if (port.TypeCode != null)
                if (!Equals(port.TypeCode, BGCalcTypeCodeRegistry.Control))
                    nameForPort = nameForPort + "[" + port.TypeCode.Name + "]";

            tooltip = nameForPort + "[" + port.Type.FullName + "]";

            portName = nameForPort;

            m_EdgeConnector = new EdgeConnector<BGCalcEdgeView>(this);
            this.AddManipulator(m_EdgeConnector);


            //default value
            if (port is BGCalcValueInputI inputI && inputI.SupportDefaultValue)
            {
                defaultValueControl = BGCalcTypeCodeControlFactory.Create(inputI.TypeCode, inputI.DefaultValue, newValue => inputI.DefaultValue = newValue);
                Add(defaultValueControl);
            }
        }


        public void OnDropOutsidePort(Edge edge, Vector2 position)
        {
            // var mousePos = (e.currentTarget as VisualElement).ChangeCoordinatesTo(contentViewContainer, e.localMousePosition);

            if (edge.input != null && edge.output != null)
            {
                //existing edge was dropped 
                edge.input.Disconnect(edge);
                edge.output.Disconnect(edge);
            }
            else
            {
                //open nodes browser
                var nodeSearchProvider = BGCalcSearchTreeProvider.Get(nodeView.Graph.Context);
                nodeSearchProvider.OnSelect = OnSelect;
                var tempGraph = BGCalcGraph.NewGraph(BGCalcTypeCodeRegistry.Int);
                
                var myVars = nodeView.Graph.Graph.GetVars(false);
                if (myVars?.Count > 0)
                {
                    for (var i = 0; i < myVars.Count; i++) myVars.GetVar(i).CloneTo(tempGraph, true);
                }
                
                nodeSearchProvider.Filter = definition =>
                {
                    var unit = definition.Create();
                    tempGraph.Init(unit);
                    return GetAutoConnectionPort(unit) != null;
                };
                SearchWindow.Open(new SearchWindowContext(position + EditorWindow.focusedWindow.position.position), nodeSearchProvider);
            }
        }

        private bool OnSelect(SearchTreeEntry entry, SearchWindowContext context)
        {
            var calcGraph = port.Unit.Graph;
            if (BGEditorUtility.ShowInfo(calcGraph.UnitsCount >= BGCalcGraph.MaxUnitsNumber, $"Max number of units={BGCalcGraph.MaxUnitsNumber} was already added")) return true;

            var graphMousePosition = nodeView.Graph.GetGraphMousePosition(context.screenMousePosition);


            var newUnit = ((BGCalcUnitDefinition)entry.userData).Create();
            calcGraph.Batch(() =>
            {
                calcGraph.AddUnit(newUnit);
                newUnit.Position = graphMousePosition;
            });

            var newNode = BGCalcNodeViewFactory.Create(nodeView.Graph, newUnit);
            var newPos = new Rect(graphMousePosition, new Vector2(newNode.style.width.value.value, newNode.style.height.value.value));
            newNode.SetPosition(newPos);
            nodeView.Graph.AddElement(newNode);

            /*
            Predicate<BGCalcPortI> filter = null;
            switch (port.PortType)
            {
                case BGCalcPortTypeEnum.ControlIn:
                    filter = p => p.PortType == BGCalcPortTypeEnum.ControlOut;
                    break;
                case BGCalcPortTypeEnum.ControlOut:
                    filter = p => p.PortType == BGCalcPortTypeEnum.ControlIn;
                    break;
                case BGCalcPortTypeEnum.ValueIn:
                    filter = p => p.PortType == BGCalcPortTypeEnum.ValueOut;
                    break;
                case BGCalcPortTypeEnum.ValueOut:
                    filter = p => p.PortType == BGCalcPortTypeEnum.ValueIn;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(port.PortType));
            }

            var portToConnect = newUnit.FindPort(filter);
            */
            var portToConnect = GetAutoConnectionPort(newUnit);
            if (portToConnect != null)
            {
                //remove existing connection
                if (port.IsSingle) DisconnectThePort();
                port.Connect(portToConnect);
                var newPortView = newNode.FindPort(portView => portView.port == portToConnect);
                BGCalcPortView from, to;
                if (Port.IsInput)
                {
                    @from = newPortView;
                    to = this;
                }
                else
                {
                    @from = this;
                    to = newPortView;
                }

                var newEdge = @from.ConnectGuiOnly(to);
                nodeView.Graph.AddElement(newEdge);
            }

            nodeView.Graph.MarkDirtyRepaint();
            return true;
        }

        public void DisconnectThePort()
        {
            if (!connected) return;
            var edgesToRemove = new List<GraphElement>();
            foreach (var connection in connections) edgesToRemove.Add(connection);
            DisconnectAll();
            if (edgesToRemove.Count > 0) nodeView.Graph.DeleteElements(edgesToRemove);
        }

        /*
        private void AddNodeOld(Vector2 position)
        {
            //add new node
            BGCalcUnitBrowser.Rebuild(new BGCalcUnitBrowser.BGCalcUnitBrowserBuildContext(
                unit =>
                {
                    bool result;
                    switch (port.PortType)
                    {
                        case BGCalcPortTypeEnum.ControlIn:
                            result = HasAny(unit.OutControls);
                            break;
                        case BGCalcPortTypeEnum.ControlOut:
                            result = HasAny(unit.InControls);
                            break;
                        case BGCalcPortTypeEnum.ValueIn:
                            result = Has(unit.OutValues, port.Type);
                            break;
                        case BGCalcPortTypeEnum.ValueOut:
                            result = Has(unit.InValues, port.Type);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                    return result;
                },
                unit =>
                {
                    var graphMousePosition = nodeView.Graph.contentViewContainer.WorldToLocal(position);

                    var newUnit = unit.Clone();
                    port.Unit.Graph.AddUnit(newUnit);
                    var newNode = new BGCalcNodeView(nodeView.Graph, newUnit);
                    newNode.Unit.Position = graphMousePosition;
                    var newPos = new Rect(graphMousePosition, new Vector2(newNode.style.width.value.value, newNode.style.height.value.value));
                    newNode.SetPosition(newPos);
                    nodeView.Graph.AddElement(newNode);

                    Predicate<BGCalcPortI> filter = null;
                    switch (port.PortType)
                    {
                        case BGCalcPortTypeEnum.ControlIn:
                            filter = p => p.PortType == BGCalcPortTypeEnum.ControlOut;
                            break;
                        case BGCalcPortTypeEnum.ControlOut:
                            filter = p => p.PortType == BGCalcPortTypeEnum.ControlIn;
                            break;
                        case BGCalcPortTypeEnum.ValueIn:
                            filter = p => p.PortType == BGCalcPortTypeEnum.ValueOut;
                            break;
                        case BGCalcPortTypeEnum.ValueOut:
                            filter = p => p.PortType == BGCalcPortTypeEnum.ValueIn;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(port.PortType));
                    }

                    var portToConnect = newUnit.FindPort(filter);
                    if (portToConnect != null)
                    {
                        port.Connect(portToConnect);
                        var newPortView = newNode.FindPort(portView => portView.port == portToConnect);
                        BGCalcPortView from, to;
                        if (Port.IsInput)
                        {
                            @from = newPortView;
                            to = this;
                        }
                        else
                        {
                            @from = this;
                            to = newPortView;
                        }

                        var newEdge = @from.ConnectGuiOnly(to);
                        nodeView.Graph.AddElement(newEdge);
                    }

                    nodeView.Graph.MarkDirtyRepaint();
                    return true;
                }
            ));

            BGPopup.Popup("Add unit", 300, 400, popup =>
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    BGCalcUnitBrowser.Gui(popup);
                    if (BGEditorUtility.EventIsRepaint) GUIUtility.ExitGUI();
                });
            });
        }
        */

        public BGCalcEdgeView ConnectGuiOnly(BGCalcPortView to)
        {
            noModelPropagation = true;
            try
            {
                return ConnectTo<BGCalcEdgeView>(to);
            }
            finally
            {
                noModelPropagation = false;
            }
        }

        /*
        private static BGCalcPortI FindFirst<T>(List<T> ports, Type type) where T : BGCalcPortI
        {
            foreach (var port in ports)
            {
                if (port.Type.IsAssignableFrom(type)) return port;
            }

            throw new Exception($"Can not find a port with type {type.Name}");
        }

        private static bool HasAny<T>(List<T> list) where T : BGCalcPortI
        {
            return list.Count > 0;
        }*/

        private BGCalcPortI GetAutoConnectionPort(BGCalcUnitI unit)
        {
            IEnumerable<BGCalcPortI> ports;
            switch (Port.PortType)
            {
                case BGCalcPortTypeEnum.ControlIn:
                    ports = unit.OutControls;
                    break;
                case BGCalcPortTypeEnum.ControlOut:
                    ports = unit.InControls;
                    break;
                case BGCalcPortTypeEnum.ValueIn:
                    ports = unit.OutValues;
                    break;
                case BGCalcPortTypeEnum.ValueOut:
                    ports = unit.InValues;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            foreach (var p in ports)
                if (port.CanConnectTo(p))
                    return p;

            return null;
        }

        public void OnDrop(GraphView graphView, Edge edge)
        {
            var toDelete = new List<Edge>();
            if (edge.input.capacity == Capacity.Single) toDelete.AddRange(edge.input.connections.Where(connection => connection != edge));
            else if (edge.output.capacity == Capacity.Single) toDelete.AddRange(edge.output.connections.Where(connection => connection != edge));

            if (toDelete.Count > 0)
            {
                foreach (var edgeToDelete in toDelete)
                {
                    edgeToDelete.input.Disconnect(edgeToDelete);
                    edgeToDelete.output.Disconnect(edgeToDelete);
                }

                graphView.DeleteElements(toDelete);
            }

            // if (graphView.graphViewChanged != null) edgesToCreate = graphView.graphViewChanged(this.m_GraphViewChange).edgesToCreate;
            graphView.AddElement(edge);
            edge.input.Connect(edge);
            edge.output.Connect(edge);
        }

        public override void Connect(Edge edge)
        {
            base.Connect(edge);

            if (!NoModelPropagation && port.IsSingle)
            {
                var input = edge.input as BGCalcPortView;
                var output = edge.output as BGCalcPortView;
                port.Connect(input == this ? output.port : input.port);
            }

            CheckDefaultControl();
        }

        public override void Disconnect(Edge edge)
        {
            if (!NoModelPropagation && port.IsSingle)
            {
                var input = edge.input as BGCalcPortView;
                var output = edge.output as BGCalcPortView;
                port.Disconnect(input == this ? output.port : input.port);
            }

            base.Disconnect(edge);

            CheckDefaultControl();
        }

        public override void DisconnectAll()
        {
            base.DisconnectAll();
            CheckDefaultControl();
        }

        private void CheckDefaultControl()
        {
            if (defaultValueControl == null) return;
            defaultValueControl.style.display = connected ? DisplayStyle.None : DisplayStyle.Flex;
        }


        public override string ToString()
        {
            return port.Unit.Title + "." + port.Name + ' ' + base.ToString();
        }

        public bool CanConnectTo(BGCalcPortView port)
        {
            // return direction == Direction.Input ? portType.IsAssignableFrom(port.portType) : port.portType.IsAssignableFrom(portType);
            return Port.CanConnectTo(port.Port);
        }
    }
}