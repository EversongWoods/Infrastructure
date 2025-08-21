/*
<copyright file="BGFieldManagerUnityScriptableObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerUnityScriptableObject : BGFieldManagerUnityAssetA<ScriptableObject>
    {
        //used for config editing only
        private string newTargetClass;
        private BGFieldUnityScriptableObject lastConfigField;
        private readonly BGEditorUtility.ResetControl resetControl = new BGEditorUtility.ResetControl();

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

        protected override GUIStyle GetButtonStyle(ScriptableObject value, BGFieldUnityAssetA<ScriptableObject> assetField, BGFieldViewContext fieldContext)
        {
            var typedField = (BGFieldUnityScriptableObject)assetField;
            if (!typedField.CanBeAssigned(value)) return fieldContext.Last ? BGStyle.CellButtonInvalid : BGStyle.CellButtonInvalidLB;

            return base.GetButtonStyle(value, assetField, fieldContext);
        }

        protected override void OnConfigEdit(BGFieldUnityAssetA<ScriptableObject> typed)
        {
            var typedField = (BGFieldUnityScriptableObject)typed;
            if (lastConfigField != typedField)
            {
                lastConfigField = typedField;
                newTargetClass = lastConfigField.ScriptableObjectType == null ? "" : lastConfigField.ScriptableObjectType.FullName;
            }

            resetControl.OnGui();

            EditorGUILayout.LabelField(new GUIContent("Current asset type:", "Type constraint for field values"),
                new GUIContent(typedField.ScriptableObjectType != null ? typedField.ScriptableObjectType.FullName : "[not set]"));

            BGEditorUtility.Horizontal(() =>
            {
                ShowAssetType(resetControl, newTargetClass, s => newTargetClass = s);
                if (BGEditorUtility.Button("Set", 50))
                {
                    if (string.IsNullOrEmpty(newTargetClass)) typedField.ScriptableObjectType = null;
                    else
                    {
                        var type = BGUtil.GetType(newTargetClass);
                        if (!BGEditorUtility.CatchException(() => CheckType(type, newTargetClass))) typedField.ScriptableObjectType = type;
                        else return;
                    }
                    BGEditorUtility.ExitOk("Changed successfully");
                }
            });
            typedField.AllowSubclasses = EditorGUILayout.Toggle(
                new GUIContent("Allow subclasses", "if set to true and 'Target class' is not null, " +
                                                   "it indicates that subclasses of target class is also acceptable as field values"),
                typedField.AllowSubclasses, BGStyle.Editor_Toggle
            );
        }

        public override AddHandler GetAddHandler() => new AddHandlerScriptableObject();
        
        private static void CheckType(Type type, string typeName)
        {
            if (type == null) throw new Exception($"Can not find type={typeName}. Please enter full class name (with namespace), for example MyNamespace.MyClass");
            if (!type.IsSubclassOf(typeof(ScriptableObject))) throw new Exception($"Type {typeName} is not a subclass of ScriptableObject");
        }

        internal static void ShowAssetType(BGEditorUtility.ResetControl resetControl, string value, Action<string> setter)
        {
            using (BGUsingEditor.LabelWidth(130))
                BGEditorUtility.TextField(
                    new GUIContent("Asset type (optional)", "Enter full class name, derived from ScriptableObject, to be a target of this field. " +
                                                            "Only objects with this type (or subclasses if AllowSubclasses=true) would be allowed to be set as values"),
                    value, setter);
            if (!BGEditorUtility.Button("Select", 60)) return;

            BGEditorUtility.GetRuntimeTypesMenu(type => type.IsClass && !type.IsAbstract && typeof(ScriptableObject).IsAssignableFrom(type),
                type => value == type.FullName, type =>
                {
                    setter(type.FullName);
                    resetControl?.RequestReset();
                }).ShowAsContext();
        }
        
        private class AddHandlerScriptableObject : AddHandlerAsset
        {
            private string typeName;
            private bool allowSubclasses;
            private readonly BGEditorUtility.ResetControl resetControl = new BGEditorUtility.ResetControl();
            protected override void Reset()
            {
                base.Reset();
                typeName = null;
            }

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                base.OnGui(meta, fieldType);
                resetControl.OnGui();
                using (BGUsingEditor.LabelWidth(130))
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        ShowAssetType(resetControl, typeName, s => typeName = s);
                    });

                    using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(typeName)))
                    {
                        BGEditorUtility.Toggle("Allow subclasses", allowSubclasses, b => allowSubclasses = b);
                    }
                }
            }

            protected override void BeforeAdd()
            {
                if (string.IsNullOrEmpty(typeName)) return;

                var type = BGUtil.GetType(typeName);
                CheckType(type, typeName);
            }

            protected override void OnAdd(BGAssetLoaderA.WithLoaderI field)
            {
                if (string.IsNullOrEmpty(typeName)) return;

                var fieldUnityObject = (BGFieldUnityScriptableObject)field;
                fieldUnityObject.ScriptableObjectType = BGUtil.GetType(typeName);
                fieldUnityObject.AllowSubclasses = allowSubclasses;
            }
        }
    }
}