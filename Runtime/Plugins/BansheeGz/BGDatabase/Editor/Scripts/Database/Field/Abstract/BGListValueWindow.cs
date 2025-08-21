/*
<copyright file="BGListValueWindow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public partial class BGListValueWindow : EditorWindow
    {
        protected Action<BGListValueWindow> Action;
        public static Func<Vector2> MousePositionProvider;

        public static void Popup(float width, float height, Action<BGListValueWindow> guiAction)
        {
            var instance = CreateInstance<BGListValueWindow>();
            instance.Action = guiAction;
            var screenPoint = MousePositionProvider?.Invoke() ?? GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            instance.ShowAsDropDown(new Rect(screenPoint.x, screenPoint.y, 1, 1), new Vector2(width, height));
        }

        private void OnGUI()
        {
            try
            {
                BGEditorUtility.WindowLayout(null, () => Action(this));
            }
            catch (ExitGUIException)
            {
                Repaint();
                throw;
            }
        }
    }
}