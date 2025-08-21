/*
<copyright file="BGDiagramGraphOverlay.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramGraphOverlay : IMGUIContainer
    {
        private readonly BGDiagramGraph graph;
        private readonly BGDiagramWindow diagramWindow;
        private bool showMiniMap;

        public BGDiagramGraphOverlay(BGDiagramGraph graph)
        {
            this.graph = graph;
            onGUIHandler = OnGUIHandler;
        }

        private void OnGUIHandler()
        {
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("", BGStyle.Settings))
                {
                    BGPopup.Popup("Diagram Settings", 300, 200, popup =>
                    {
                        BGEditorUtility.Toggle("Show minimap", showMiniMap, b =>
                        {
                            showMiniMap = b;
                            if(showMiniMap) graph.AddMiniMap();
                            else graph.RemoveMiniMap();
                        });
                    });
                }
            });
        }
    }
}