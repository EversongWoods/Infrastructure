/*
<copyright file="BGRuntimeDatabaseWindow.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimeDatabaseWindow
    {
        // private Rect area;

        private bool dragging;
        private Vector2 dragPosition;

        private readonly Queue<Action> contentActions = new Queue<Action>();
        private readonly BGWindowParameters windowParameters;
        private readonly BGRuntimeDatabaseWindowResizer windowResizer;
        private readonly BGHotKey minimizeKey;
        private readonly BGHotKey showHideKey;
        private readonly Func<string> nameProvider;
        private Action contentAction;
        private readonly Action onMouseUp;

        private BGGUICustomization guiCustomization;
        public BGWindowParameters WindowParameters => windowParameters;

        public BGGUICustomization GuiCustomization
        {
            get => guiCustomization;
            set => guiCustomization = value;
        }

        public Rect Area
        {
            get => windowParameters.area;
            set => windowParameters.area = value;
        }

        private bool InsideTitle =>
            new Rect(windowParameters.area) {height = BGRuntimeUtility.MinHeight, width = windowParameters.area.width - BGRuntimeUtility.MinHeight * 2}.Contains(Event.current.mousePosition);

        public BGRuntimeDatabaseWindow(Action contentAction, BGWindowParameters windowParameters, BGHotKey minimizeKey, BGHotKey showHideKey, Action onMouseUp,
            Func<string> nameProvider, BGGUICustomization guiCustomization)
        {
            this.contentAction = contentAction;
            this.windowParameters = windowParameters;
            this.minimizeKey = minimizeKey;
            this.showHideKey = showHideKey;
            this.onMouseUp = onMouseUp;
            this.nameProvider = nameProvider;
            this.guiCustomization = guiCustomization;
            windowResizer = new BGRuntimeDatabaseWindowResizer(this);
        }

        public void Gui()
        {
            using (BGUsingRuntime.CursorColor(Color.black))
            {
                using (BGUsingRuntime.DisableGUI(BGRuntimePopup.Active))
                {
                    ProcessInput();
                    Window();
                    AfterGui();
                }

                BGRuntimePopup.Gui();
            }
        }

        private void Window()
        {
            if (windowParameters.closed) return;

            GUILayout.BeginArea(!windowParameters.minimized ? windowParameters.area : new Rect(windowParameters.area) {height = BGRuntimeUtility.MinHeight, width = 140});

            //title
            Title();

            if (!windowParameters.minimized)
            {
                //content
                BGRuntimeUtility.Vertical(BGRuntimeStyle.Box, () =>
                {
                    contentAction();
                }, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            }

            GUILayout.EndArea();
        }

        private void Title()
        {
            if (windowParameters.windowTitle == BGWindowParameters.WindowHeaderEnum.Hidden) return;
            
            BGRuntimeUtility.Horizontal(() =>
            {
                var titleHeight = guiCustomization.WindowTitleHeight;
                var style = new GUIStyle(BGRuntimeStyle.WindowTitle)
                {
                    fontSize = BGGUICustomization.DefaultFontSize + guiCustomization.titleFontSizeExtra,
                    padding =
                    {
                        left = titleHeight + 4,
                    }
                };

                GUILayout.Label( GetHeader(), style, GUILayout.Height(titleHeight));
                var lastRect = GUILayoutUtility.GetLastRect();
                if (BGRuntimeUtility.EventIsRepaint)
                {
                    GUI.DrawTexture(new Rect
                    {
                        x = lastRect.x,
                        y = lastRect.y,
                        width = titleHeight,
                        height = titleHeight
                    }, BGBinaryRuntimeResources.BGDatabaseIcon.Texture);
                }

                if (GUI.Button(new Rect(lastRect)
                {
                    x = lastRect.xMax - (titleHeight * 2) + 1,
                    width = titleHeight - 2,
                    y = lastRect.y + 1,
                    height = lastRect.yMax - 2
                }, windowParameters.minimized ? "O" : "_", BGRuntimeStyle.Button))
                {
                    windowParameters.minimized = !windowParameters.minimized;
                }

                if (GUI.Button(new Rect(lastRect)
                {
                    x = lastRect.xMax - titleHeight + 1,
                    width = titleHeight - 2,
                    y = lastRect.y + 1,
                    height = lastRect.yMax - 2
                }, "X", BGRuntimeStyle.Button))
                {
                    windowParameters.closed = true;
                }
            });
        }

        private string GetHeader()
        {
            switch (windowParameters.windowTitle)
            {
                case BGRuntimeDatabaseWindow.BGWindowParameters.WindowHeaderEnum.BGDatabase:
                    return "BGDatabase";
                case BGRuntimeDatabaseWindow.BGWindowParameters.WindowHeaderEnum.MetaName:
                    return nameProvider();
                case BGRuntimeDatabaseWindow.BGWindowParameters.WindowHeaderEnum.Empty:
                case BGRuntimeDatabaseWindow.BGWindowParameters.WindowHeaderEnum.Hidden:
                    return "";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void ProcessInput()
        {
            if (!windowParameters.closed)
            {
                var mousePosition = Event.current.mousePosition;

                //dragndrop
                if (Event.current.type == EventType.MouseDown && InsideTitle && !windowParameters.movingIsDisabled)
                {
                    dragging = true;
                    dragPosition = mousePosition;
                }

                if (Event.current.type == EventType.MouseUp)
                {
                    if (dragging) dragging = false;
                    else onMouseUp();
                }

                if (dragging)
                {
                    var delta = mousePosition - dragPosition;
                    windowParameters.area.x += delta.x;
                    windowParameters.area.y += delta.y;
                    dragPosition = mousePosition;
                }
            }

            if (minimizeKey.Pressed) windowParameters.minimized = !windowParameters.minimized;
            if (showHideKey.Pressed) windowParameters.closed = !windowParameters.closed;
        }

        private void AfterGui()
        {
            if (!windowParameters.closed && !windowParameters.minimized)
            {
                windowResizer.Process();
            }
        }

        public void Push(Action gui)
        {
            contentActions.Enqueue(contentAction);
            contentAction = gui;
        }

        public void Pop()
        {
            contentAction = contentActions.Dequeue();
        }


        [Serializable]
        public class BGWindowParameters
        {
            public enum WindowHeaderEnum
            {
                BGDatabase, MetaName, Empty, Hidden
            }
            
            [Tooltip("Screen rectangle for editor window")]
            public Rect area = new Rect(100, 100, 670, 200);

            [Tooltip("Should editor be minimized on start")]
            public bool minimized;

            [Tooltip("Should editor be hidden on start")]
            public bool closed;

            [Tooltip("Windows can not be moved if it's true")]
            public bool movingIsDisabled;

            [Tooltip("Windows can not be resized if it's true")]
            public bool resizingIsDisabled;
            
            [Tooltip("Options to show as window header")]
            public WindowHeaderEnum windowTitle;
        }

        [Serializable]
        public class BGHotKey
        {
            [Tooltip("Shortcut key")] public KeyCode key;

            [Tooltip("Should Shift key also be pressed")]
            public bool keyShift;

            [Tooltip("Should Ctrl key also be pressed")]
            public bool keyCtrl;

            [Tooltip("Should Alt key also be pressed")]
            public bool keyAlt;

            public bool Pressed
            {
                get
                {
                    if (key == KeyCode.None) return false;
                    if (Event.current.type != EventType.KeyDown) return false;
                    if (Event.current.keyCode != key) return false;
                    if (keyShift && !Event.current.shift) return false;
                    if (keyCtrl && !Event.current.control) return false;
                    if (keyAlt && !Event.current.alt) return false;
                    return true;
                }
            }
        }
    }
}