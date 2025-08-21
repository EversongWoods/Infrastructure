/*
<copyright file="BGRuntimeDatabaseWindowResizer.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimeDatabaseWindowResizer
    {
        private const int MinWidth = 200;
        private const int MinHeight = 100;

        private enum ResizeMode
        {
            None,
            Horizontal,
            Vertical,
            Diagonal
        }

        private readonly BGRuntimeDatabaseWindow window;
        private ResizeMode resizeMode;
        private Vector2 draggingStartPosition;

        public BGRuntimeDatabaseWindowResizer(BGRuntimeDatabaseWindow window)
        {
            this.window = window;
        }

        public void Process()
        {
            if (window.WindowParameters.resizingIsDisabled) return;
            if (Event.current.type == EventType.MouseUp) resizeMode = ResizeMode.None;

            var mousePosition = Event.current.mousePosition;
            var area = window.Area;
            var resizeDTexture = BGBinaryRuntimeResources.BGResizeD.Texture;

            /*//width
            if (new Rect(area)
            {
                x = area.xMax - resizeDTexture.width * .5f,
                y = area.y,
                width = resizeDTexture.width,
                height = area.height - BGRuntimeUtility.MinHeight * .5f
            }.Contains(mousePosition))
            {
                DrawResizeCursor(mousePosition, BGBinaryRuntimeResources.BGResizeH.Texture);
                if (Event.current.type == EventType.MouseDown) resizeMode = ResizeMode.Horizontal;
            }
            //height
            else if (new Rect(area)
            {
                x = area.x,
                y = area.yMax - resizeDTexture.height * .5f,
                width = area.width - BGRuntimeUtility.MinHeight * .5f,
                height = resizeDTexture.height
            }.Contains(mousePosition))
            {
                DrawResizeCursor(mousePosition, BGBinaryRuntimeResources.BGResizeV.Texture);

                if (Event.current.type == EventType.MouseDown) resizeMode = ResizeMode.Vertical;
            }
            //diagonal
            else*/ if (new Rect(area)
            {
                x = area.xMax - resizeDTexture.width * .5f,
                y = area.yMax - resizeDTexture.height * .5f,
                width = resizeDTexture.width,
                height = resizeDTexture.height
            }.Contains(mousePosition))
            {
                BGRuntimeUtility.DrawResizeCursor(mousePosition, resizeDTexture);

                if (Event.current.type == EventType.MouseDown) resizeMode = ResizeMode.Diagonal;
            }
            else
            {
                Cursor.visible = true;
            }


            switch (resizeMode)
            {
                case ResizeMode.None:
                    break;
                case ResizeMode.Horizontal:
                    AdjustWidth(mousePosition);
                    break;
                case ResizeMode.Vertical:
                    AdjustHeight(mousePosition);
                    break;
                case ResizeMode.Diagonal:
                    AdjustWidth(mousePosition);
                    AdjustHeight(mousePosition);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void AdjustHeight(Vector2 mousePosition)
        {
            if (mousePosition.y - window.Area.y > MinHeight) window.Area = new Rect(window.Area) {height = mousePosition.y - window.Area.y};
        }

        private void AdjustWidth(Vector2 mousePosition)
        {
            if (mousePosition.x - window.Area.x > MinWidth) window.Area = new Rect(window.Area) {width = mousePosition.x - window.Area.x};
        }
    }
}