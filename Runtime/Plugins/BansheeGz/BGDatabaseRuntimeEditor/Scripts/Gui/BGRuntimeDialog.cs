/*
<copyright file="BGRuntimeDialog.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


using UnityEngine;

namespace Origine.BGDatabase
{
    public static class BGRuntimeDialog
    {
        public static void Info(string message)
        {
            BGRuntimeDatabaseEditor.Popup(300,140, "Info", () =>
            {
                var messageStyle = GUI.skin.textArea;
                var buttonStyle = GUI.skin.button;
                if (BGRuntimeDatabaseEditor.I != null && BGRuntimeDatabaseEditor.I.GUICustomization != null)
                {
                    messageStyle = BGRuntimeDatabaseEditor.I.GUICustomization.GetPopupStyle(messageStyle);
                    buttonStyle = BGRuntimeDatabaseEditor.I.GUICustomization.GetPopupStyle(buttonStyle);
                }
                GUILayout.TextArea(message, messageStyle, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                return GUILayout.Button("Ok", buttonStyle);
            });
        }
    }
}