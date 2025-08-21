/*
<copyright file="BGCalcGraphOverlay.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcGraphOverlay : IMGUIContainer
    {
        // private const string DragKey = "BGVarId";
        private readonly BGCalcGraph graph;
        private readonly BGCalcGraphView graphView;
        private readonly BGCalcVariablesTable table;
        private bool expanded = false;

        public BGCalcGraphOverlay(BGCalcGraph graph, BGCalcGraphView graphView)
        {
            this.graph = graph;
            this.graphView = graphView;
            table = new BGCalcVariablesGraphTable(graph)
            {
                name = "Variables & tools",
                OnBeforeVarDelete = variable =>
                {
                    var toRemove = new List<GraphElement>();
                    graphView.nodes.ForEach(node =>
                    {
                        var nodeView = (BGCalcNodeView)node;
                        if (!(nodeView.Unit is BGCalcUnitVarA unit)) return;
                        if (unit.GraphVar != variable) return;
                        toRemove.Add(nodeView);
                        var ports = nodeView.FindPorts(null);
                        foreach (var port in ports)
                        {
                            var connections = port.connections;
                            foreach (var connection in connections) toRemove.Add(connection);
                            port.DisconnectAll();
                        }
                    });
                    graphView.DeleteElements(toRemove);
                }
            };
            onGUIHandler = OnGUIHandler;
            table.OnHeaderDrawDelegate = () =>
            {
                RefreshButton();
                if (GUILayout.Button("Tools >>", BGStyle.Button, GUILayout.Height(18)))
                {
                    var menu = new GenericMenu();
                    menu.AddItem(new GUIContent("Graph to JSON file"), false, () =>
                    {
                        try
                        {
                            BGEditorUtility.SaveFile("Graph to JSON file", Application.dataPath, "graph.json", "json", file =>
                            {
                                BGEditorUtility.CatchException(() =>
                                {
                                    var text = graph.ToJsonString();
                                    File.WriteAllText(file, text);
                                });
                            });
                        }
                        catch (ExitGUIException) { }
                    });
                    menu.AddItem(new GUIContent("Graph from JSON file"), false, () =>
                    {
                        try
                        {
                            BGEditorUtility.OpenFile("Graph from JSON file", Application.dataPath, "json", file =>
                            {
                                BGEditorUtility.CatchException(() =>
                                {
                                    var text = File.ReadAllText(file);
                                    graph.Clear();
                                    graph.FromJsonString(text);
                                    graphView.Build();
                                });
                            });
                        }
                        catch (ExitGUIException) { }
                    });
                    menu.ShowAsContext();
                }

                if (!GUILayout.Button("", BGStyle.ButtonGraphCollapse, GUILayout.Width(18))) return;
                expanded = false;
                GUIUtility.ExitGUI();
            };
            table.MarkDirtyRepaint = MarkDirtyRepaint;
        }

        private void RefreshButton()
        {
            if (!GUILayout.Button(new GUIContent("Refresh", "Refresh graph view. This can be required if database structure is changed and the changes won't show up"),
                BGStyle.Button, GUILayout.Height(18))) return;

            var content = graph.ToBytes();
            graph.Clear();
            graph.FromBytes(new ArraySegment<byte>(content));
            graphView.Build();
            graphView.MarkDirtyRepaint();
        }

        public override bool canGrabFocus => true;

        private void OnGUIHandler()
        {
            if (expanded)
                try
                {
                    table.Gui();
                }
                catch (ExitGUIException e)
                {
                    // Debug.Log("exit");
                    // MarkDirtyRepaint();
                    throw e;
                }
            else
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label("Variables & tools", BGStyle.TableName, GUILayout.Width(120));
                    RefreshButton();
                    if (GUILayout.Button("", BGStyle.ButtonGraphExpand, GUILayout.Width(18)))
                    {
                        expanded = true;
                        GUIUtility.ExitGUI();
                    }

                    GUILayout.FlexibleSpace();
                });
        }
    }
}