/*
<copyright file="BGResizer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGResizer
    {
        private Vector2 imageSize = new Vector2(4, 4);

        private Texture2D cursor;
        private float startPos = -1;
        private readonly bool skipUi;
        private readonly bool useVertical;

        public BGResizer(bool skipUi = false, bool useVertical = false)
        {
            this.skipUi = skipUi;
            this.useVertical = useVertical;
//            cursor = useVertical ? BGIcon.Instance[BGIcon.Image.BGCursorVResize] : BGIcon.Instance[BGIcon.Image.BGCursorHResize];
//            Cursor.SetCursor(cursor, new Vector2(cursor.width * .5f, cursor.height * .5f), CursorMode.Auto);
        }

        public bool Active => startPos >= 0;

        public void Process(int width, float height, Action<float> resizeStarted, Action<float> dragging) =>
            Process(width, width, height, resizeStarted, dragging);

        public void Process(int guiWidth, int inputWidth, float height, Action<float> resizeStarted, Action<float> dragging)
        {
            var guiRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Width(guiWidth), GUILayout.Height(height));
            Rect inputRect;
            if (inputWidth == guiWidth) inputRect = guiRect;
            else
            {
                var delta = inputWidth - guiWidth;
                inputRect = new Rect(guiRect.x - delta * .5f, guiRect.y, guiRect.width + delta, guiRect.height);
            }

            Process(guiRect, inputRect, resizeStarted, dragging);
        }

        public void Process(Rect rect, Action<float> resizeStarted, Action<float> dragging, bool forceMouseDown = false) =>
            Process(rect, rect, resizeStarted, dragging, forceMouseDown);

        public void Process(Rect guiRect, Rect inputRect, Action<float> resizeStarted, Action<float> dragging, bool forceMouseDown = false)
        {
            Gui(guiRect);

            Input(inputRect, resizeStarted, dragging, forceMouseDown);
        }

        public void Input(Rect rect, Action<float> resizeStarted, Action<float> dragging, bool forceMouseDown = false)
        {
            var mousePos = Event.current.mousePosition;

            if (CheckCancellation()) return;

            EditorGUIUtility.AddCursorRect(rect, useVertical ? MouseCursor.ResizeVertical : MouseCursor.ResizeHorizontal);
            if (Event.current.type == EventType.MouseDown || forceMouseDown)
            {
                if (rect.Contains(mousePos))
                {
                    startPos = useVertical ? mousePos.y : mousePos.x;
                    resizeStarted?.Invoke(startPos);
                    Event.current.Use();
                    return;
                }

                startPos = -1;
            }

            if (startPos > 0 && Event.current.type == EventType.MouseDrag)
            {
                if (useVertical) dragging(mousePos.y - startPos);
                else dragging(mousePos.x - startPos);
            }
        }

        public bool CheckCancellation()
        {
            var type = Event.current.type;
            if (startPos > 0 && (type == EventType.MouseUp || type == EventType.MouseLeaveWindow))
            {
                startPos = -1;
                return true;
            }

            return false;
        }

        public void Gui(Rect rect)
        {
            if (!skipUi) GUI.DrawTextureWithTexCoords(new Rect(rect) { y = rect.y + 2 }, BGBinaryResources.BGCheckerbox.Texture, new Rect(0, 0, 1, 1));
        }
    }
}