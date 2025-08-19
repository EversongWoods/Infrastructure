/*
<copyright file="BGCalcWindow.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

using UnityEditor;

using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcWindow : EditorWindow
    {
        public static BGCalcWindow LastWindow;
        private static Action OnChange;
        private static BGCalcGraph LastGraph;

        private BGCalcGraphView graphView;
        private BGCalcGraphViewContext context;
        private bool invalidContent;

        public static void OpenWindow(BGCalcGraphViewContext context, Action onChange = null)
        {
            if (context?.Graph == null)
            {
                BGEditorUtility.ExitOk("Can not open a graph, cause the graph is null. Try to reload BGDatabase window");
                return;
            }
            try
            {
                var window = GetWindow<BGCalcWindow>();
                window.Init(context, onChange);
                window.Show();
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        private void OnEnable()
        {
            MarkWindowObsolete();
        }

        private void OnFocus()
        {
            LastWindow = this;
        }

        private void OnDisable()
        {
            Release();
            CleanListener();
            if (LastWindow == this) LastWindow = null;
        }

        private void Init(BGCalcGraphViewContext ctx, Action onChange = null)
        {
            CleanListener();

            invalidContent = false;
            context = ctx;
            LastGraph = ctx.Graph;
            OnChange = onChange;
            if (onChange != null) LastGraph.OnAnyChange += OnChange;

            titleContent = new GUIContent("BGDatabase:Graph");

            rootVisualElement.Clear();

            Release();
            graphView = new BGCalcGraphView(context);

            // hot keys
            // graphView.RegisterCallback<KeyDownEvent>(KeyDown);

            //add to root element
            rootVisualElement.Add(graphView);
            graphView.StretchToParentSize();
            //position
            var transformPosition = new Vector3(-graphView.StartNode.Unit.Position.x + position.width * .2f, -graphView.StartNode.Unit.Position.y + position.height * .2f, 0);
            graphView.viewTransform.position = transformPosition;

            //background
            var gridBackground = new BGGraphBackground(
                new Color(1, 1, 1, .1f),
                new Color(1, 1, 1, .1f),
                (Color)new Color32(32, 32, 32, 255),
                100
            );
            graphView.Add(gridBackground);
            gridBackground.SendToBack();

            //repaint
            rootVisualElement.MarkDirtyRepaint();
        }

        private static void CleanListener()
        {
            if (OnChange != null && LastGraph != null) LastGraph.OnAnyChange -= OnChange;
        }

        private void OnGUI()
        {
            if (invalidContent) return;
            if (graphView?.Graph != null && context != null)
            {
                var contextGraph = context.Graph;
                if (contextGraph == null) MarkWindowObsolete();
                else if (graphView.Graph != contextGraph) Init(context);
            }
        }

        private void Release()
        {
            graphView?.Release();
        }

        private void MarkWindowObsolete()
        {
            invalidContent = true;
            rootVisualElement.Clear();
            var label = new Label("Please, re-open this window, cause the context was lost!")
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