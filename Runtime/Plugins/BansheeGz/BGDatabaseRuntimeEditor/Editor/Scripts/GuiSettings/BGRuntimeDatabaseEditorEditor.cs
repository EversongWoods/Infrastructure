/*
<copyright file="BGRuntimeDatabaseEditorEditor.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGRuntimeDatabaseEditor))]
    public class BGRuntimeDatabaseEditorEditor : UnityEditor.Editor
    {
        private BGRuntimeDatabaseEditor editor;
        private bool settings;

        protected virtual void OnEnable()
        {
            editor = (BGRuntimeDatabaseEditor) this.target;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUI.BeginChangeCheck();
            
            settings = EditorGUILayout.Foldout(settings, "Settings");
            if (settings)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("settingMode"));
                switch (editor.SettingMode)
                {
                    case BGRuntimeDatabaseEditor.SettingsMode.Simple:
                        EditorGUILayout.PropertyField(serializedObject.FindProperty("defaultPageSize"));
                        BGEditorUtility.Horizontal(() =>
                        {
                            EditorGUILayout.PrefixLabel("Table settings");
                            if (BGEditorUtility.Button("Edit")) BGRuntimeEditorWindow.Open(editor, serializedObject);
                        });
                        break;
                    case BGRuntimeDatabaseEditor.SettingsMode.EditorFormat:
                        EditorGUILayout.PropertyField(serializedObject.FindProperty("settingsFilePath"));
                        EditorGUILayout.PropertyField(serializedObject.FindProperty("defaultSettings"));
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            if (EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
            }
        }
    }
}