/*
<copyright file="BGGraphBackground.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    //this class was reversed-engineered (the target class is GridBackground )
    //the reason why it was reversed-engineered- is because the color of lines is the same as the color of graph background- so lines are not visible! 
    public class BGGraphBackground : ImmediateModeElement
    {
        private static readonly Color s_DefaultLineColor = new Color(0f, 0f, 0f, 0.18f);
        private static readonly Color s_DefaultThickLineColor = new Color(0f, 0f, 0f, 0.38f);
        private static readonly Color s_DefaultGridBackgroundColor = new Color(0.17f, 0.17f, 0.17f, 1.0f);

        private float m_Spacing;
        private float spacing => m_Spacing;

        private int m_ThickLines = 10;
        private int thickLines => m_ThickLines;

        private Color m_LineColor = s_DefaultLineColor;
        private Color lineColor => m_LineColor;

        private Color m_ThickLineColor = s_DefaultThickLineColor;
        private Color thickLineColor => m_ThickLineColor;

        private Color m_GridBackgroundColor = s_DefaultGridBackgroundColor;
        private Color gridBackgroundColor => m_GridBackgroundColor;

        private VisualElement m_Container;
        private MethodInfo applyWireMaterialMethod;

        public BGGraphBackground(Color lineColor, Color thickLineColor, Color gridBackgroundColor, float spacing)
        {
            m_LineColor = lineColor;
            m_ThickLineColor = thickLineColor;
            m_GridBackgroundColor = gridBackgroundColor;
            m_Spacing = spacing;
            applyWireMaterialMethod = BGPrivate.GetMethod(typeof(HandleUtility), "ApplyWireMaterial", new Type[0]);

            pickingMode = PickingMode.Ignore;

            this.StretchToParentSize();
        }

        private Vector3 Clip(Rect clipRect, Vector3 _in)
        {
            if (_in.x < clipRect.xMin) _in.x = clipRect.xMin;
            if (_in.x > clipRect.xMax) _in.x = clipRect.xMax;

            if (_in.y < clipRect.yMin) _in.y = clipRect.yMin;
            if (_in.y > clipRect.yMax) _in.y = clipRect.yMax;


            return _in;
        }


        protected override void ImmediateRepaint()
        {
            var target = parent;

            var graphView = target as GraphView;
            if (graphView == null) throw new InvalidOperationException("GridBackground can only be added to a GraphView");

            m_Container = graphView.contentViewContainer;
            var clientRect = graphView.layout;

            // Since we're always stretch to parent size, we will use (0,0) as (x,y) coordinates
            clientRect.x = 0;
            clientRect.y = 0;

            var containerScale = new Vector3(m_Container.transform.matrix.GetColumn(0).magnitude,
                m_Container.transform.matrix.GetColumn(1).magnitude,
                m_Container.transform.matrix.GetColumn(2).magnitude);
            var containerTranslation = m_Container.transform.matrix.GetColumn(3);
            var containerPosition = m_Container.layout;

            // background
            // HandleUtility.ApplyWireMaterial();
            // BGPrivate.Invoke(typeof(HandleUtility), "ApplyWireMaterial");
            applyWireMaterialMethod.Invoke(null, null);

            GL.Begin(GL.QUADS);
            GL.Color(gridBackgroundColor);
            GL.Vertex(new Vector3(clientRect.x, clientRect.y));
            GL.Vertex(new Vector3(clientRect.xMax, clientRect.y));
            GL.Vertex(new Vector3(clientRect.xMax, clientRect.yMax));
            GL.Vertex(new Vector3(clientRect.x, clientRect.yMax));
            GL.End();

            // vertical lines
            var from = new Vector3(clientRect.x, clientRect.y, 0.0f);
            var to = new Vector3(clientRect.x, clientRect.height, 0.0f);

            var tx = Matrix4x4.TRS(containerTranslation, Quaternion.identity, Vector3.one);

            from = tx.MultiplyPoint(from);
            to = tx.MultiplyPoint(to);

            from.x += containerPosition.x * containerScale.x;
            from.y += containerPosition.y * containerScale.y;
            to.x += containerPosition.x * containerScale.x;
            to.y += containerPosition.y * containerScale.y;

            var thickGridLineX = from.x;
            var thickGridLineY = from.y;

            // Update from/to to start at beginning of clientRect
            from.x = @from.x % (spacing * containerScale.x) - spacing * containerScale.x;
            to.x = from.x;

            from.y = clientRect.y;
            to.y = clientRect.y + clientRect.height;

            while (from.x < clientRect.width)
            {
                from.x += spacing * containerScale.x;
                to.x += spacing * containerScale.x;

                GL.Begin(GL.LINES);
                GL.Color(lineColor);
                GL.Vertex(Clip(clientRect, from));
                GL.Vertex(Clip(clientRect, to));
                GL.End();
            }

            var thickLineSpacing = spacing * thickLines;
            from.x = to.x = thickGridLineX % (thickLineSpacing * containerScale.x) - thickLineSpacing * containerScale.x;

            while (from.x < clientRect.width + thickLineSpacing)
            {
                GL.Begin(GL.LINES);
                GL.Color(thickLineColor);
                GL.Vertex(Clip(clientRect, from));
                GL.Vertex(Clip(clientRect, to));
                GL.End();

                from.x += spacing * containerScale.x * thickLines;
                to.x += spacing * containerScale.x * thickLines;
            }

            // horizontal lines
            from = new Vector3(clientRect.x, clientRect.y, 0.0f);
            to = new Vector3(clientRect.x + clientRect.width, clientRect.y, 0.0f);

            from.x += containerPosition.x * containerScale.x;
            from.y += containerPosition.y * containerScale.y;
            to.x += containerPosition.x * containerScale.x;
            to.y += containerPosition.y * containerScale.y;

            from = tx.MultiplyPoint(from);
            to = tx.MultiplyPoint(to);

            from.y = to.y = @from.y % (spacing * containerScale.y) - spacing * containerScale.y;
            from.x = clientRect.x;
            to.x = clientRect.width;

            while (from.y < clientRect.height)
            {
                from.y += spacing * containerScale.y;
                to.y += spacing * containerScale.y;

                GL.Begin(GL.LINES);
                GL.Color(lineColor);
                GL.Vertex(Clip(clientRect, from));
                GL.Vertex(Clip(clientRect, to));
                GL.End();
            }

            thickLineSpacing = spacing * thickLines;
            from.y = to.y = thickGridLineY % (thickLineSpacing * containerScale.y) - thickLineSpacing * containerScale.y;

            while (from.y < clientRect.height + thickLineSpacing)
            {
                GL.Begin(GL.LINES);
                GL.Color(thickLineColor);
                GL.Vertex(Clip(clientRect, from));
                GL.Vertex(Clip(clientRect, to));
                GL.End();

                from.y += spacing * containerScale.y * thickLines;
                to.y += spacing * containerScale.y * thickLines;
            }
        }
    }
}