/*
<copyright file="BGCalcCopyPaste.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;

using UnityEditor.Experimental.GraphView;

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcCopyPaste
    {
        private readonly BGCalcGraphView graphView;

        public BGCalcCopyPaste(BGCalcGraphView graphView)
        {
            this.graphView = graphView;
        }

        public string Serialize(IEnumerable<GraphElement> elements)
        {
            if (elements == null) return null;
            var graphElements = elements.ToList();
            if (graphElements.Count == 0) return null;

            // var myGraph = graphView.Graph;
            var otherGraph = BGCalcGraph.NewGraph(null);

            foreach (var var in graphView.Graph.GetVars(true).Variables)
            {
                var container = otherGraph.GetVars(true);
                container.AddVar(var);
            }

            var my2Other = new List<Tuple<BGCalcUnitI, BGCalcUnitI>>();

            //add nodes
            foreach (var element in graphElements)
            {
                if (!(element is BGCalcNodeView node)) continue;
                if (node is BGCalcNodeViewStart) continue;
                my2Other.Add(Tuple.Create(node.Unit, CloneNode(otherGraph, node.Unit)));
            }

            //add ports
            foreach (var tuple in my2Other)
            {
                var myUnit = tuple.Item1;
                var otherUnit = tuple.Item2;
                var myPorts = myUnit.Ports;
                foreach (var myPort in myPorts)
                {
                    var otherPort = otherUnit.FindPort(myPort.Id);
                    if (otherPort == null) continue;
                    BGCalcPortI connectedPort;
                    switch (myPort.PortType)
                    {
                        case BGCalcPortTypeEnum.ControlIn:
                        case BGCalcPortTypeEnum.ValueOut:
                            continue;
                        case BGCalcPortTypeEnum.ControlOut:
                            connectedPort = ((BGCalcControlOutputI)myPort).ConnectedPort;
                            break;
                        case BGCalcPortTypeEnum.ValueIn:
                            var valueInputI = (BGCalcValueInputI)myPort;
                            connectedPort = valueInputI.ConnectedPort;
                            if (valueInputI.HasDefaultValue) ((BGCalcValueInputI)otherPort).DefaultValue = valueInputI.DefaultValue;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                    if (connectedPort != null)
                    {
                        var otherConnectedUnit = FindSecondUnit(my2Other, connectedPort.Unit);

                        var otherConnectedPort = otherConnectedUnit?.FindPort(connectedPort.Id);
                        if (otherConnectedPort != null)
                            //port in the serialized data
                            otherPort.Connect(otherConnectedPort);
                    }
                }
            }

            var result = new BGCalcSaverString(otherGraph).Save();
            return result;
        }

        private static BGCalcUnitI FindSecondUnit(List<Tuple<BGCalcUnitI, BGCalcUnitI>> first2Second, BGCalcUnitI firstUnit)
        {
            BGCalcUnitI secondUnit = null;
            foreach (var pair in first2Second)
            {
                if (pair.Item1 != firstUnit) continue;
                secondUnit = pair.Item2;
                break;
            }

            return secondUnit;
        }

        private static BGCalcUnitI CloneNode(BGCalcGraph toGraph, BGCalcUnitI unit)
        {
            //unit
            var cloneUnit = (BGCalcUnitI)Activator.CreateInstance(unit.GetType());

            //pos
            cloneUnit.Position = unit.Position;

            //vars
            var vars = unit.GetVars();
            if (vars != null && vars.Count > 0) vars.CloneTo(cloneUnit);

            // toGraph.Init(cloneUnit);
            // toGraph.AddUnitNoInit(cloneUnit);
            toGraph.AddUnit(cloneUnit);

            return cloneUnit;
        }


        public void UnserializeAndPaste(string operationName, string data)
        {
            if (string.IsNullOrEmpty(data)) return;

            var myGraph = graphView.Graph;
            var otherGraph = BGCalcGraph.ExistingGraph();
            new BGCalcLoaderString().Load(otherGraph, data);

            //start node is first node
            if (otherGraph.UnitsCount <= 1) return;

            if (BGEditorUtility.ShowInfo(myGraph.UnitsCount + otherGraph.UnitsCount > BGCalcGraph.MaxUnitsNumber,
                $"Can not paste nodes: maximum number of nodes {BGCalcGraph.MaxUnitsNumber} is exceeded")) return;

            graphView.ClearSelection();

            var other2My = new List<Tuple<BGCalcUnitI, BGCalcUnitI>>();
            graphView.Graph.Batch(() =>
            {
                var topLeftPos = new Vector2(float.MaxValue, float.MaxValue);
                otherGraph.ForEachUnit(unit =>
                {
                    other2My.Add(Tuple.Create(unit, CloneNode(myGraph, unit)));

                    var unitPosition = unit.Position;
                    if (topLeftPos.x > unitPosition.x) topLeftPos.x = unitPosition.x;
                    if (topLeftPos.y > unitPosition.y) topLeftPos.y = unitPosition.y;
                }, unit => !(unit is BGCalcUnitGraphStart));

                //adjust positions
                // var mousePosition = graphView.GetGraphMousePosition(Event.current.mousePosition);
                var mousePosition = graphView.LocalMousePosition;
                var delta = mousePosition - topLeftPos;
                foreach (var tuple in other2My) tuple.Item2.Position += delta;

                //ports
                foreach (var tuple in other2My)
                {
                    var otherUnit = tuple.Item1;
                    var myUnit = tuple.Item2;
                    var otherPorts = otherUnit.Ports;
                    foreach (var otherPort in otherPorts)
                    {
                        var myPort = myUnit.FindPort(otherPort.Id);
                        if (myPort == null) continue;
                        BGCalcPortI connectedPort;
                        switch (otherPort.PortType)
                        {
                            case BGCalcPortTypeEnum.ControlIn:
                            case BGCalcPortTypeEnum.ValueOut:
                                continue;
                            case BGCalcPortTypeEnum.ControlOut:
                                connectedPort = ((BGCalcControlOutputI)otherPort).ConnectedPort;
                                break;
                            case BGCalcPortTypeEnum.ValueIn:
                                var valueInputI = (BGCalcValueInputI)otherPort;
                                connectedPort = valueInputI.ConnectedPort;
                                if (valueInputI.HasDefaultValue) ((BGCalcValueInputI)myPort).DefaultValue = valueInputI.DefaultValue;
                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }

                        if (connectedPort != null)
                        {
                            var myConnectedUnit = FindSecondUnit(other2My, connectedPort.Unit);

                            var myConnectedPort = myConnectedUnit?.FindPort(connectedPort.Id);
                            if (myConnectedPort != null)
                                //port in the serialized data
                                myPort.Connect(myConnectedPort);
                        }
                    }
                }
            });
            //add to graph view
            /*
            var views = new List<BGCalcNodeView>();
            foreach (var unit in units)
            {
                var addNode = graphView.AddNode(unit);
                views.Add(addNode);
                graphView.AddToSelection(addNode);
            }

            //connect
            var edges = graphView.ConnectNodes(views);
            foreach (var edge in edges) graphView.AddToSelection(edge);
        */

            //probably it's easier to reload the graph view
            graphView.Build();
            foreach (var tuple in other2My)
            {
                var viewNode = graphView.FindNode(view => view.Unit == tuple.Item2);
                if (viewNode == null) continue;
                graphView.AddToSelection(viewNode);
            }
        }
    }
}