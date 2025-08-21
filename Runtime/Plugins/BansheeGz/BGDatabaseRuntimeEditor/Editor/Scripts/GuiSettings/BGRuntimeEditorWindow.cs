/*
<copyright file="BGRuntimeEditorWindow.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGRuntimeEditorWindow : EditorWindow
    {
        private BGRuntimeEditorMetaTree tree;
        // private BGScrollView.DefaultScrollView scrollView;

        public static void Open(BGRuntimeDatabaseEditor editor, SerializedObject serializedObject)
        {
            var window = EditorWindow.GetWindow(typeof(BGRuntimeEditorWindow), true, "Table Settings", true) as BGRuntimeEditorWindow;
            window.tree = new BGRuntimeEditorMetaTree(editor, serializedObject){UseScrollView = true};
            var vector2 = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            window.ShowAsDropDown(new Rect(vector2.x, vector2.y, 2f, 2f), new Vector2(400, 400));
        }

        private void OnGUI()
        {
            if (tree == null)
            {
                BGEditorUtility.Label("Please, reopen this window cause context is lost");
                return;
            }
            // if (scrollView == null) scrollView = new BGScrollView.DefaultScrollView(tree.Gui);
            BGEditorUtility.TabPanel("Table settings", () =>
            {
                tree.Gui();
            });
        }
    }
}