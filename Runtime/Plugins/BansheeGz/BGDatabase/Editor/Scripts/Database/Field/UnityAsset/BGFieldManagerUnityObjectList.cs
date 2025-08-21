/*
<copyright file="BGFieldManagerUnityObjectList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerUnityObjectList : BGFieldManagerA
    {
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var typed = (BGFieldUnityObjectList)field;
            var list = typed.GetStoredValue(entity.Index);
            var hasValue = false;
            var message = new StringBuilder();
            if (list == null || list.Count == 0) message.Append("[None]");
            else
            {
                hasValue = true;
                message.Append('[').Append(list.Count).Append("] ");
                const int max = 5;
                for (var i = 0; i < max && i < list.Count; i++)
                {
                    if (i != 0) message.Append(" | ");
                    var value = list[i];
                    message.Append(string.IsNullOrEmpty(value) ?"[None]" : value);
                }
                if (list.Count > max) message.Append("| ").Append(list.Count - max).Append(" more...");
            }
            if (!GUILayout.Button(message.ToString(), BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, hasValue), fieldContext.Options)) return;

            //button was clicked
            BGEditorUtility.ResetKeyboardControl();
            context.SetLastEditRequestEntityId(entity.Id, field.Id);
            
            BGUnityObjectListWindow.Open(typed, entity);
        }

        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typedField = (BGFieldUnityObjectList)field;
                var assetType = typedField.AssetType == null ? "" : typedField.AssetType.FullName;
                BGPopup.Popup("Edit loader settings", 500, 200, popup =>
                {
                    BGFieldManagerUnityAssetA<Object>.EditLoader(typedField.AssetLoader.GetType(), newLoaderType =>
                    {
                        typedField.AssetLoader = BGUtil.Create<BGAssetLoaderA>(newLoaderType, false);
                        GUIUtility.ExitGUI();
                    });

                    BGAssetLoaderManagerA.GetManager(typedField.AssetLoader.GetType()).Edit(typedField.AssetLoader);

                    if (assetType == null) assetType = typedField.AssetType == null ? "" : typedField.AssetType.FullName;


                    BGEditorUtility.Horizontal(() =>
                    {
                        assetType = EditorGUILayout.TextField(new GUIContent("Asset type:", "Type constraint for field values. Must derive from UnityEngine.Object"),
                            assetType, BGStyle.Editor_textField);

                        if (!BGEditorUtility.Button("Change", 60)) return;

                        if (string.IsNullOrEmpty(assetType)) typedField.AssetType = null;
                        else
                        {
                            var type = BGUtil.GetType(assetType);
                            if (!BGEditorUtility.CatchException(() => BGFieldManagerUnityObject.CheckType(type, assetType))) typedField.AssetType = type;
                        }

                        BGEditorUtility.ExitOk("Changed successfully");
                    });

                    typedField.AllowSubclasses = EditorGUILayout.Toggle(
                        new GUIContent("Allow subclasses", "if set to true and 'Asset type' is not null, " +
                                                           "it indicates that subclasses of Asset type is also acceptable as field values"),
                        typedField.AllowSubclasses, BGStyle.Editor_Toggle);

                });
            };
        }
        
        public override AddHandler GetAddHandler() => new AddHandlerAsset();

        internal class AddHandlerAsset : AddHandler
        {
            private BGAssetLoaderA loader;
            private string typeName;
            private bool allowSubclasses;

            public AddHandlerAsset() => Reset();

            private void Reset()
            {
                try
                {
                    loader = BGUtil.Create<BGAssetLoaderA>(BGEditorPrefs.DefaultAssetLoader, false);
                    loader.ConfigFromString(BGEditorPrefs.DefaultAssetLoaderConfig);
                }
                catch
                {
                    loader = new BGAssetLoaderResources();
                }
                typeName = null;
            }

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                BGFieldManagerUnityAssetA<Object>.EditLoader(loader.GetType(), newLoader => loader = BGUtil.Create<BGAssetLoaderA>(newLoader, false));
                BGAssetLoaderManagerA.GetManager(loader.GetType()).Edit(loader);
                using (BGUsingEditor.LabelWidth(130))
                {
                    BGEditorUtility.TextField("Asset type (optional)", typeName, s => typeName = s);
                    using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(typeName)))
                    {
                        BGEditorUtility.Toggle("Allow subclasses", allowSubclasses, b => allowSubclasses = b);
                    }
                }
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                if (!string.IsNullOrEmpty(typeName))
                {
                    var type = BGUtil.GetType(typeName);
                    BGFieldManagerUnityObject.CheckType(type, typeName);
                }

                var field = BGUtil.Create<BGField>(fieldType, false, meta, name) as BGAssetLoaderA.WithLoaderI;
                field.AssetLoader = loader;

                if (!string.IsNullOrEmpty(typeName))
                {
                    var fieldUnityObject = (BGFieldUnityObjectList)field;
                    fieldUnityObject.AssetType = BGUtil.GetType(typeName);
                    fieldUnityObject.AllowSubclasses = allowSubclasses;
                }
                Save();
                Reset();
            }

            private void Save()
            {
                try
                {
                    BGEditorPrefs.DefaultAssetLoader = loader.GetType().FullName;
                    BGEditorPrefs.DefaultAssetLoaderConfig = loader.ConfigToString();
                }
                catch
                {
                    //ignore
                }
            }
        }
    }
}