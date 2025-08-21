/*
<copyright file="BGMultilineStringEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGMultilineStringEditor
    {
        private static bool openRequest;
        private static int fromId;
        public static bool Active => openRequest;
        private static BGEditorPrefs.KeyConfig config;

        private static bool OpenKeyPressed
        {
            get
            {
                if (config == null) config = BGEditorPrefs.MultiEditor;
                return config.e && config.IsPressed;
            }
        }

        public static void ResetConfig() => config = null;

        public static void Before()
        {
            if (openRequest) return;
            openRequest = GUIUtility.keyboardControl > 0 && OpenKeyPressed;

            if (openRequest)
            {
                if (!BGLastControlIdProvider.Supported) openRequest = false;
                else fromId = BGLastControlIdProvider.LastControlId + 1;
            }
        }

        public static void After(BGEntityViewContext context, BGField<string> field, BGEntity entity)
        {
            if (!openRequest) return;
            EditorWindow.focusedWindow?.Repaint();
            //we cannot open the window on other events because we don't know the coordinates 
            if (!BGEditorUtility.EventIsRepaint) return;
            
            var toId = BGLastControlIdProvider.LastControlId;
            if (GUIUtility.keyboardControl < fromId || GUIUtility.keyboardControl > toId) return;
            
            openRequest = false;
            
            var lastRect = GUILayoutUtility.GetLastRect();
            var controlPos = GUIUtility.GUIToScreenPoint(new Vector2(lastRect.xMax, lastRect.yMax));
            var transferFocus = new BGTableFocusController.TransferFocus();
            BGPopup.Popup("Edit value for " + (string.IsNullOrEmpty(entity.Name) ? "#" +entity.Index : entity.Name)  + "." + field.Name, 700, 300, popup =>
            {
                BGTextAreaFieldEditor.Gui(transferFocus, context, entity, field);
                if (OpenKeyPressed) popup.Close();
            }, null, () => controlPos);
            
        }
    }
}