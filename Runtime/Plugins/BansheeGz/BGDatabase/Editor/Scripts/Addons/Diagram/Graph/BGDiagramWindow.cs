/*
<copyright file="BGDiagramWindow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGDiagramWindow : EditorWindow
    {
        private bool invalidContent;
        private BGDiagramGraph graph;

        public static void OpenWindow(BGAddonDiagram addon)
        {
            if (BGEditorUtility.ShowInfo(addon == null,"Can not open a graph because the diagram addon is null. Try to reload BGDatabase window")) return;

            var window = GetWindow<BGDiagramWindow>();
            window.Init(addon);
            window.Show();
        }

        private void OnEnable() => MarkWindowObsolete();

        private void Init(BGAddonDiagram addon)
        {
            invalidContent = false;

            titleContent = new GUIContent("BGDatabase:Diagram");

            rootVisualElement.Clear();

            Release();
            graph = new BGDiagramGraph( addon);

            //add to root element
            rootVisualElement.Add(graph);
            graph.StretchToParentSize();
            //position
            // var transformPosition = new Vector3(-graphView.StartNode.Unit.Position.x + position.width * .2f, -graphView.StartNode.Unit.Position.y + position.height * .2f, 0);
            // graphView.viewTransform.position = transformPosition;

            //background
            var gridBackground = new BGGraphBackground(
                new Color(1, 1, 1, .1f),
                new Color(1, 1, 1, .1f),
                (Color)new Color32(32, 32, 32, 255),
                100
            );
            graph.Add(gridBackground);
            gridBackground.SendToBack();

            //repaint
            rootVisualElement.MarkDirtyRepaint();
        }
        private void Release() => graph?.Release();
        private void MarkWindowObsolete()
        {
            invalidContent = true;
            rootVisualElement.Clear();
            var label = new Label("Please re-open this window because the context was lost!")
            {
                style =
                {
                    color = new StyleColor(Color.red),
                    fontSize = 22
                }
            };
            rootVisualElement.Add(label);
            rootVisualElement.MarkDirtyRepaint();
        }
    }
}