/*
<copyright file="BGWithIdEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGWithId), true)]
    public partial class BGWithIdEditor : UnityEditor.Editor
    {
        private void OnEnable()
        {
            // BGStyle.Init();
        }

        public override void OnInspectorGUI()
        {
//            BGEditorUtility.UniformStyle(() =>
//            {
            serializedObject.Update();

            var idProperty = serializedObject.FindProperty("IdString");

            var idRef = (BGWithId)target;
            if (idRef.Id.IsEmpty) BGEditorUtility.HelpBox("Id is not valid", MessageType.Error);


            BGEditorUtility.Horizontal(() =>
            {
                var idString = idProperty.stringValue;
                EditorGUILayout.PropertyField(idProperty);

                if (!string.Equals(idString, idProperty.stringValue))
                    try
                    {
                        idRef.Id = new BGId(idProperty.stringValue);
                    }
                    catch
                    {
                        idRef.Id = BGId.Empty;
                    }
            });
            BGEditorUtility.Horizontal(() =>
            {
                if (GUILayout.Button("Copy", BGStyle.Button)) BGEditorUtility.CopyToClipboard(idRef.Id.ToString());
                if (GUILayout.Button("Paste", BGStyle.Button)) Paste(idRef, idProperty);
                if (GUILayout.Button("Clear", BGStyle.Button)) Clear(idRef, idProperty);
                if (GUILayout.Button("New id", BGStyle.Button) && BGEditorUtility.Confirm("Are you sure you want to assign new id?")) NewId(idRef, idProperty);
            });


            serializedObject.ApplyModifiedProperties();

//            });
        }

        private void Clear(BGWithId idRef, SerializedProperty idProperty)
        {
            BGEditorUtility.Confirm("Are you sure you want to clear id value?", () =>
            {
                idRef.Id = BGId.Empty;
                idProperty.stringValue = BGId.Empty.ToString();
            });
        }

        private void Paste(BGWithId idRef, SerializedProperty idProperty)
        {
            var bufferValue = BGEditorUtility.GetClipboardValue();
            var id = BGId.Parse(bufferValue);
            BGEditorUtility.ExitIf(id.IsEmpty, "Value in the clipboard is not a valid id value. Value= [" + (string.IsNullOrEmpty(bufferValue) ? "null" : bufferValue) + "]");

            idRef.Id = id;
            idProperty.stringValue = id.ToString();
        }

        private static void NewId(BGWithId idRef, SerializedProperty idProperty)
        {
            idRef.Id = BGId.NewId;
            idProperty.stringValue = idRef.Id.ToString();
        }
    }
}