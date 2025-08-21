/*
<copyright file="BGFieldReferenceDrawer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomPropertyDrawer(typeof(BGFieldReference), true)]
    public class BGFieldReferenceDrawer : BGMetaReferenceDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (!BGRepo.DefaultRepoLoaded) BGRepo.Load();

            var isBase = IsBase(property);

            var fieldProp = property.FindPropertyRelative("fieldId");
            BGMetaEntity meta = null;

            EditorGUI.BeginProperty(position, label, property);
            try
            {
                if (isBase) meta = ShowMeta(new Rect(position) { height = EditorGUIUtility.singleLineHeight }, property, label, () => fieldProp.stringValue = null);
                else if (!ExtractMeta(position, property, ref meta)) return;

                using (BGUsingEditor.DisableGUI(meta == null))
                {
                    Rect fieldRect;
                    if (isBase)
                    {
                        fieldRect = new Rect(position) { y = position.y + EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing, height = EditorGUIUtility.singleLineHeight };
                        fieldRect = EditorGUI.PrefixLabel(fieldRect, new GUIContent(" "));
                    }
                    else fieldRect = EditorGUI.PrefixLabel(position, label);

                    BGField field = null;
                    if (meta != null)
                    {
                        var entityId = GetId(fieldProp.stringValue);
                        if (!entityId.IsEmpty) field = meta.GetField(entityId, false);
                    }

                    if (GUI.Button(fieldRect, field == null ? "[None]" : field.Name, field == null ? BGStyle.ButtonError : BGStyle.Button))
                    {
                        var view = new BGFBFieldsList(meta, new BGDBField.FieldPath(field, null));
                        BGPopup.Popup("Choose a field", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => view.Gui(), popup =>
                        {
                            view.OnSelect = f =>
                            {
                                popup.Close();
                                ChangeField(fieldProp, f == null ? null : f.TargetField);
                                GUIUtility.ExitGUI();
                            };
                        });
                    }

                    AdditionalProperties(isBase, position, label, meta, property, fieldProp);
                }
            }
            finally
            {
                EditorGUI.EndProperty();
            }
        }

        protected virtual void AdditionalProperties(bool isBase, Rect position, GUIContent label, BGMetaEntity metaEntity, SerializedProperty property, SerializedProperty fieldProp)
        {
        }

        private static void ChangeField(SerializedProperty fieldProp, BGField f)
        {
            Undo.RecordObject(fieldProp.serializedObject.targetObject, "");
            fieldProp.stringValue = f?.Id.ToString();
            fieldProp.serializedObject.ApplyModifiedProperties();
        }


        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (IsBase(property))
            {
                var lineCount = 2;
                return EditorGUIUtility.singleLineHeight * lineCount + EditorGUIUtility.standardVerticalSpacing * (lineCount - 1);
            }

            return EditorGUIUtility.singleLineHeight;
        }

        protected virtual bool IsBase(SerializedProperty property) => string.Equals(property.type, "BGFieldReference");

        /*
        private class FieldsList : BGListView<BGField>
        {
            private readonly List<BGField> fields = new List<BGField>();

            public FieldsList(BGMetaEntity meta, BGField selected) : base("Fields", null, selected)
            {
                Provider = () => meta.FindFields(fields);
            }
        }
    */
    }
}