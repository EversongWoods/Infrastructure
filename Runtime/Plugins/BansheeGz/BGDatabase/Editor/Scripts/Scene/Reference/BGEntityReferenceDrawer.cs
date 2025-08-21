/*
<copyright file="BGEntityReferenceDrawer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomPropertyDrawer(typeof(BGEntityReference), true)]
    public class BGEntityReferenceDrawer : BGMetaReferenceDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (!BGRepo.DefaultRepoLoaded) BGRepo.Load();

            var isBase = IsBase(property);

            var entityProp = property.FindPropertyRelative("entityId");
            BGMetaEntity meta = null;

            EditorGUI.BeginProperty(position, label, property);
            try
            {
                if (isBase) meta = ShowMeta(new Rect(position) { height = EditorGUIUtility.singleLineHeight }, property, label, () => entityProp.stringValue = null);
                else if (!ExtractMeta(position, property, ref meta)) return;

                using (BGUsingEditor.DisableGUI(meta == null))
                {
                    Rect entityRect;
                    if (isBase)
                    {
                        entityRect = new Rect(position) { y = position.y + EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing, height = EditorGUIUtility.singleLineHeight };
                        entityRect = EditorGUI.PrefixLabel(entityRect, new GUIContent(" "));
                    }
                    else entityRect = EditorGUI.PrefixLabel(position, label);

                    BGEntity entity = null;
                    if (meta != null)
                    {
                        var entityId = GetId(entityProp.stringValue);
                        if (!entityId.IsEmpty) entity = meta.GetEntity(entityId);
                    }

                    if (GUI.Button(entityRect, entity == null ? "[None]" : BGEditorUtility.GetEntityName(entity), entity == null ? BGStyle.ButtonError : BGStyle.Button))
                    {
                        if (BGEntityNavigation.OnNavigationButtonPressed(entity, BGEntityNavigation.EffectOrigin.RefField)) return;
                        var manager = BGMetaManagerA.GetManager(meta.GetType());
                        manager.ChoseObject(meta, newEntity =>
                        {
                            ChangeEntity(entityProp, newEntity);
                        });
                    }

                    var oldEnabled = GUI.enabled;
                    GUI.enabled = true;
                    BGEntityDragNDrop.DragArea(GUILayoutUtility.GetLastRect(), newEntity =>
                    {
                        var metaChanged = meta == null || meta.Id != newEntity.MetaId;
                        if (metaChanged)
                        {
                            MemberInfo notUsed = null;
                            var reference = GetTargetObjectOfProperty(property, ref notUsed) as BGEntityReference;
                            if (!reference.MetaIdConstraint.IsEmpty && newEntity.MetaId != reference.MetaIdConstraint)
                            {
                                BGEditorUtility.ShowInfo("Can not assign this entity because it has wrong meta");
                                return;
                            }

                            Undo.RecordObject(entityProp.serializedObject.targetObject, "");
                            entityProp.stringValue = newEntity.Id.ToString();
                            property.FindPropertyRelative("metaId").stringValue = newEntity.MetaId.ToString();
                            entityProp.serializedObject.ApplyModifiedProperties();
                        }
                        else ChangeEntity(entityProp, newEntity);
                    });
                    GUI.enabled = oldEnabled;
                }
            }
            finally
            {
                EditorGUI.EndProperty();
            }
            BGEntityNavigation.ProcessEffect(BGEntityNavigation.EffectOrigin.RefField);
        }

        internal static void ChangeEntity(SerializedProperty entityProp, BGEntity e)
        {
            Undo.RecordObject(entityProp.serializedObject.targetObject, "");
            entityProp.stringValue = e?.Id.ToString();
            entityProp.serializedObject.ApplyModifiedProperties();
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

        private static bool IsBase(SerializedProperty property) => property.type.StartsWith("BGEntityReference");
    }
}