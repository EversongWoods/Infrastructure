/*
<copyright file="BGFieldManagerUnityScriptableObject.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerUnityScriptableObject : BGFieldManagerUnityAssetA<ScriptableObject>
    {
        private string newTargetClass;

        public override string SupportedFileFormats => "asset";

        protected override void ShowValue(Rect rect, ScriptableObject value)
        {
            GUI.DrawTexture(rect, AssetPreview.GetMiniThumbnail(value));
        }

        protected override string CanBeAssigned(BGFieldUnityAssetA<ScriptableObject> assetField, Object o)
        {
            var typedField = (BGFieldUnityScriptableObject)assetField;
            var objectType = typedField.ScriptableObjectType;
            if (objectType == null) return null;

            if (objectType == o.GetType()) return null;
            
            switch (typedField.AllowSubclasses)
            {
                case false:
                    return "ScriptableObject type should be =\"" + objectType.FullName + "\"";
                case true when !o.GetType().IsSubclassOf(objectType):
                    return "ScriptableObject type should be =\"" + objectType.FullName + "\" or be its subclass";
            }

            return null;
        }

        protected override void OnConfigEdit(BGFieldUnityAssetA<ScriptableObject> typed)
        {
            var typedField = (BGFieldUnityScriptableObject)typed;
            EditorGUILayout.LabelField(new GUIContent("Target class:", "Type constraint for field values"),
                new GUIContent(typedField.ScriptableObjectType != null ? typedField.ScriptableObjectType.FullName : "[not set]"));

            BGEditorUtility.Horizontal(() =>
            {
                newTargetClass = EditorGUILayout.TextField(
                    new GUIContent("New target class:", "Enter full class name, derived from ScriptableObject, to be a target of this field. " +
                                                        "Only objects with this type (or subclasses if AllowSubclasses=true) would be allowed to be set as values"),
                    newTargetClass
                );
                if (BGEditorUtility.Button("Set", 50))
                {
                    BGEditorUtility.ExitIf(string.IsNullOrEmpty(newTargetClass), "Please, enter full class name (with namespace), for example MyNamespace.MyClass");
                    var type = BGUtil.GetType(newTargetClass);
                    BGEditorUtility.ExitIf(type == null, "Can not find type $. Please, enter full class name (with namespace), for example MyNamespace.MyClass", newTargetClass);
                    BGEditorUtility.ExitIf(!type.IsSubclassOf(typeof(ScriptableObject)), "Type should be a subclass of ScriptableObject");

                    typedField.ScriptableObjectType = type;
                }
            });
            typedField.AllowSubclasses = EditorGUILayout.Toggle(
                new GUIContent("Allow subclasses", "if set to true and 'Target class' is not null, " +
                                                   "it indicates that subclasses of target class is also acceptable as field values"),
                typedField.AllowSubclasses, BGStyle.Editor_Toggle
            );
        }
    }
}