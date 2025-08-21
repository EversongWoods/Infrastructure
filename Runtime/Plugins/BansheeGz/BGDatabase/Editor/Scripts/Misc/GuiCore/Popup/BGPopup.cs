/*
<copyright file="BGPopup.cs" company="Origine">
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
    public partial class BGPopup : EditorWindow
    {
        public Action<BGPopup> Action;
        private bool closeRequested;
        private Action<EditorWindow> onClose;

        public static BGPopup Popup(string titleName, float width, float height, Action<BGPopup> guiAction, Action<BGPopup> initAction = null, Func<Vector2> mousePositionProvider = null,
            Action<EditorWindow> onClose = null)
        {
            var popup = GetPopup(titleName, guiAction, initAction, onClose);
            popup.Popup(width, height, mousePositionProvider);
            return popup;
        }

        public void Popup(float width, float height, Func<Vector2> mousePositionProvider = null)
        {
            var screenPoint = mousePositionProvider?.Invoke() ?? GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            ShowAsDropDown(new Rect(screenPoint.x, screenPoint.y, 2, 2), new Vector2(width, height));
        }

        public static BGPopup GetPopup(string titleName, Action<BGPopup> guiAction, Action<BGPopup> initAction, Action<EditorWindow> onClose)
        {
            var popup = GetWindow(typeof(BGPopup), true, titleName, true) as BGPopup;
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