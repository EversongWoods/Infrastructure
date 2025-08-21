/*
<copyright file="BGRuntimeEntityToolSaveLoadA.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    public abstract class BGRuntimeEntityToolSaveLoadA : BGRuntimeEntityTool
    {
        public static string Path;

        protected void FilePopup(string buttonName, Action onClick, Action additional = null)
        {
            BGRuntimeDatabaseEditor.Popup(400, 80, buttonName + " database", () =>
            {
                BGRuntimeUtility.Horizontal(() =>
                {
                    var style = BGRuntimeUtility.PopupLabelStyle;
                    GUILayout.Label("Path", style, GUILayout.Width(style.CalcSize(new GUIContent("Path")).x));
                    Path = GUILayout.TextField(Path, BGRuntimeUtility.PopupTextStyle);
                });
                BGRuntimeUtility.Horizontal(() =>
                {
                    additional?.Invoke();
                    if (GUILayout.Button(buttonName, BGRuntimeUtility.PopupButtonStyle)) onClick();
                });

                return false;
            });
        }
    }
}