/*
<copyright file="BGCellReferenceRenderer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomPropertyDrawer(typeof(BGCellReference), true)]
    public class BGCellReferenceRenderer : BGFieldReferenceDrawer
    {
        protected override void AdditionalProperties(bool isBase, Rect position, GUIContent label, BGMetaEntity meta, SerializedProperty property, SerializedProperty fieldProp)
        {
            var entityProp = property.FindPropertyRelative("entityId");

            //COPIED FROM BGEntityReferenceDrawer (with some modifications)
            Rect entityRect;
            if (isBase)
            {
                entityRect = new Rect(position) { y = position.y + EditorGUIUtility.singleLineHeight * 2 + EditorGUIUtility.standardVerticalSpacing * 2, height = EditorGUIUtility.singleLineHeight };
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
                var manager = BGMetaManagerA.GetManager(meta.GetType());
                manager.ChoseObject(meta, newEntity =>
                {
                    BGEntityReferenceDrawer.ChangeEntity(entityProp, newEntity);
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
                    var reference = GetTargetObjectOfProperty(property, ref notUsed) as BGCellReference;
                    if (!reference.MetaIdConstraint.IsEmpty && newEntity.MetaId != reference.MetaIdConstraint)
                    {
                        BGEditorUtility.ShowInfo("Can not assign this entity because it has wrong meta");
                        return;
                    }

                    Undo.RecordObject(entityProp.serializedObject.targetObject, "");
                    entityProp.stringValue = newEntity.Id.ToString();
                    fieldProp.stringValue = null;
                    property.FindPropertyRelative("metaId").stringValue = newEntity.MetaId.ToString();
                    entityProp.serializedObject.ApplyModifiedProperties();
                }
                else BGEntityReferenceDrawer.ChangeEntity(entityProp, newEntity);
            });

            //value
            var valueRect = new Rect(position) { y = position.y + EditorGUIUtility.singleLineHeight * 3 + EditorGUIUtility.standardVerticalSpacing * 3, height = EditorGUIUtility.singleLineHeight };
            valueRect = EditorGUI.PrefixLabel(valueRect, new GUIContent(" "));
            var value = "value=N/A";
            if (meta != null && entity != null && BGId.TryParse(fieldProp.stringValue, out var fieldId))
            {
                var field = meta.GetField(fieldId, false);
                if (field != null)
                {
                    var valueAsObject = field.GetValue(entity.Index);
                    value = valueAsObject == null ? "value=null" : "value=" + valueAsObject.ToString();
                }
            }

            GUI.Label(valueRect, value);
            GUI.enabled = oldEnabled;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (IsBase(property))
            {
                const int lineCount = 4;
                return EditorGUIUtility.singleLineHeight * lineCount + EditorGUIUtility.standardVerticalSpacing * (lineCount - 1);
            }

            return EditorGUIUtility.singleLineHeight;
        }

        protected override bool IsBase(SerializedProperty property) => property.type.StartsWith("BGCellReference");
    }
}