/*
<copyright file="BGPopup2.cs" company="Origine">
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
    public class BGPopup2 : EditorWindow
    {
        public Action<BGPopup2> Action;
        private bool closeRequested;
        private Action<EditorWindow> onClose;

        public static BGPopup2 Popup(string titleName, float width, float height, Action<BGPopup2> guiAction, Action<BGPopup2> initAction = null, Func<Vector2> mousePositionProvider = null,
            Action<EditorWindow> onClose = null)
        {
            var popup = GetPopup(titleName,  guiAction, initAction, onClose);
            var screenPoint = mousePositionProvider?.Invoke() ?? GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            popup.ShowAsDropDown(new Rect(screenPoint.x, screenPoint.y, 2, 2), new Vector2(width, height));
            return popup;
        }

        public static BGPopup2 GetPopup(string titleName, Action<BGPopup2> guiAction, Action<BGPopup2> initAction, Action<EditorWindow> onClose)
        {
            var popup = GetWindow(typeof(BGPopup2), true, titleName, true) as BGPopup2;
            popup.Action = guiAction;
            popup.onClose = onClose;
            initAction?.Invoke(popup);
            return popup;
        }

        private void OnGUI()
        {
            if (Action == null)
            {
                Close();
                return;
            }
            try
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    Action(this);
                });
            }
            catch (ExitGUIException)
            {
                Repaint();
                throw;
            }
        }

        private void OnDestroy() => onClose?.Invoke(this);
        
        public void CloseIf(bool condition, string message, params object[] parameters)
        {
            if (!condition) return;
            EditorUtility.DisplayDialog("Error", BGUtil.Format(message, parameters), "ok");
            Close();
            GUIUtility.ExitGUI();
        }

    }
}