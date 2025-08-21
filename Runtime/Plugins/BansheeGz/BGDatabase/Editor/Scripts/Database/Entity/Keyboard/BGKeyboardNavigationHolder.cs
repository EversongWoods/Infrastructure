/*
<copyright file="BGKeyboardNavigationHolder.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGKeyboardNavigationHolder
    {
        public BGKeyboardNavigation KeyboardNavigation;
        private readonly EditorWindow window;

        public BGKeyboardNavigationHolder(EditorWindow window)
        {
            //for main window only
            if (window != null)
            {
                if (BGRepoWindow.Active && window == BGRepoWindow.Instance) this.window = BGRepoWindow.Instance;
            }
            else if (BGRepoWindow.Active) this.window = BGRepoWindow.Instance;
        }

        public void BeforeGui()
        {
            if (window == null) return;
            if (KeyboardNavigation != null) return;
            var currentEvent = Event.current;
            if (currentEvent.type == EventType.KeyDown && currentEvent.control)
            {
                BGKeyboardNavigation.Direction? direction = null;
                switch (currentEvent.keyCode)
                {
                    case KeyCode.UpArrow:
                    {
                        direction = BGKeyboardNavigation.Direction.Up;
                        break;
                    }
                    case KeyCode.DownArrow:
                    {
                        direction = BGKeyboardNavigation.Direction.Down;
                        break;
                    }
                    case KeyCode.RightArrow:
                    {
                        direction = BGKeyboardNavigation.Direction.Right;
                        break;
                    }
                    case KeyCode.LeftArrow:
                    {
                        direction = BGKeyboardNavigation.Direction.Left;
                        break;
                    }
                }

                if (direction != null && BGLastControlIdProvider.Supported && GUIUtility.keyboardControl > 0)
                    KeyboardNavigation = new BGKeyboardNavigation(window, direction.Value, GUIUtility.keyboardControl);
            }
        }

        public void AfterGui()
        {
            if (window == null) return;
            if (KeyboardNavigation != null && KeyboardNavigation.After()) KeyboardNavigation = null;
        }
    }
}