/*
<copyright file="BGFieldManagerUnityAssetArrayA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFieldManagerUnityAssetArrayA<T> : BGFieldManagerA, BGFieldManagerA.PopupEditorI where T : UnityEngine.Object
    {
        private static readonly KeyValuePair<long, string>[] Size2Label =
        {
            new KeyValuePair<long, string>(1, " Byte"),
            new KeyValuePair<long, string>(2, " Bytes"),
            new KeyValuePair<long, string>(1024, " KB"),
            new KeyValuePair<long, string>(1048576, " MB"), // Note: 1024 ^ 2 = 1026 (xor operator)
            new KeyValuePair<long, string>(1073741824, " GB"),
            new KeyValuePair<long, string>(1099511627776, " TB"),
            new KeyValuePair<long, string>(1125899906842620, " PB"),
            new KeyValuePair<long, string>(1152921504606850000, " EB")
        };


        private readonly Action<BGField> EditAction = field =>
        {
            var typed = (BGFieldUnityAssetArrayA<T>)field;
            BGPopup.Popup("Choose a loader", 400, 200, popup =>
            {
                var loaderTypes = BGAssetLoaderA.LoaderTypes;
//                if (typed.SupportedLoaders != null) loaderTypes = loaderTypes.Intersect(typed.SupportedLoaders).ToList();
                var names = loaderTypes.ConvertAll(BGAttribute.GetName).ToArray();
                var index = loaderTypes.FindIndex(type => type == typed.AssetLoader.GetType());

                var newIndex = EditorGUILayout.Popup("Loader", index, names, BGStyle.Editor_MiniPopup);
                if (newIndex != index)
                {
                    typed.AssetLoader = BGUtil.Create<BGAssetLoaderA>(loaderTypes[newIndex], false);
                    GUIUtility.ExitGUI();
                }

                BGAssetLoaderManagerA.GetManager(typed.AssetLoader.GetType()).Edit(typed.AssetLoader);
            });
        };

        //================ Popup
        public event Action<object, BGField, BGEntity> OnOpen;

        public void Open(BGField field, BGEntity entity)
        {
            OnOpen?.Invoke(this, field, entity);
        }


        public abstract string SupportedFileFormats { get; }


        public override Action<BGField> GetEditSettings() => EditAction;

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var assetField = (BGFieldUnityAssetArrayA<T>)field;
            var loaderManager = BGAssetLoaderManagerA.GetManager(assetField.AssetLoader.GetType());

            loaderManager.BeforeEdit(assetField.AssetLoader);

//            var value = assetField[entity.Index];
            var path = assetField.GetStoredValue(entity.Index);
//            if (value == null && path != null) value = loaderManager.TryToLoadAll<T>(path);
            var noPath = string.IsNullOrEmpty(path);
            var value = noPath ? null : loaderManager.TryToLoadAll<T>(path, assetField.AssetLoader);

            bool buttonPressed;
            Rect buttonRect;
            if (value == null || value.Length == 0)
            {
                buttonPressed = BGFieldManagerUnityAssetA<T>.ShowNotLoadedButton(path, fieldContext);
                buttonRect = GUILayoutUtility.GetLastRect();
            }
            else
            {
                var oldWidth = fieldContext.Width;

                fieldContext.Set(oldWidth - fieldContext.Height, fieldContext.Height);
                buttonPressed = GUILayout.Button($"[{value.Length}] {path}" , BGStyle.CellButton, fieldContext.Options);
                buttonRect = GUILayoutUtility.GetLastRect();


                //preview
                fieldContext.Set(fieldContext.Height, fieldContext.Height);

//                GUILayout.Label("", BGStyle.Get(BGStyle.Name.Cell), fieldContext.Options);
                GUILayoutUtility.GetRect(fieldContext.Height, fieldContext.Height, fieldContext.Options);

                var newRect = new Rect(buttonRect)
                    { x = buttonRect.max.x + 1, y = buttonRect.y + 1, width = buttonRect.height - 2, height = buttonRect.height - 2 };
                ShowValue(newRect, value[0]);

                fieldContext.Set(oldWidth, fieldContext.Height);
            }

            //drag n drop
            BGEditorUtility.DragArea<UnityEngine.Object>(buttonRect, obj =>
            {
                if (!(obj is T))
                {
                    var error = CanBeResolved(obj);
                    BGEditorUtility.ExitIf(error != null, $"This object can not be assigned to this field, the error is '{error}'");
                }

                string assetPath = null;
                try
                {
                    assetPath = loaderManager.ResolvePath(assetField.AssetLoader, obj);
                }
                catch (Exception e)
                {
                    BGEditorUtility.Exit("This object path can not be resolved with field's loader= $. Error: $", assetField.AssetLoader.Name, e.Message);
                }

                context.SetLastUpdatedFieldId(field.Id);
                assetField.SetStoredValue(entity.Index, assetPath);
                CheckIfAvailable(loaderManager, assetField.AssetLoader, assetPath);
                GUIUtility.ExitGUI();
            });


            if (!buttonPressed) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);
            Open(field, entity);
            BGPopup.Popup("Asset details", 360, 200, popup =>
            {
                var fullPath = value != null && value.Length > 0 ? AssetDatabase.GetAssetPath(value[0]) : null;
                BGEditorUtility.Horizontal(() =>
                {
                    var rect = GUILayoutUtility.GetRect(146, 146, BGEditorUtility.GetOptions(146, 146));

                    if (value != null && value.Length > 0) ShowValue(rect, value[0]);
                    else GUI.Label(rect, "No value");

                    BGEditorUtility.Vertical(() =>
                    {
                        if (BGEditorUtility.Button("Choose"))
                            loaderManager.ChosePath(assetField.AssetLoader, SupportedFileFormats, newPath =>
                            {
                                context.SetLastUpdatedFieldId(field.Id);
                                assetField.SetStoredValue(entity.Index, newPath);

                                CheckIfAvailable(loaderManager, assetField.AssetLoader, newPath);
                            });

                        if (value != null && value.Length > 0 || path != null)
                            if (BGEditorUtility.Button("Clear value"))
                            {
                                context.SetLastUpdatedFieldId(field.Id);
                                assetField.SetStoredValue(entity.Index, null);
                                popup.Close();
                            }

                        if (value != null && value.Length > 0)
                        {
                            BGEditorUtility.Label("Type:" + value.GetType().Name);
                            var absolutePath = BGEditorUtility.GetAbsolutePath(fullPath);
                            if (File.Exists(absolutePath))
                            {
                                BGEditorUtility.Label("Size:" + ToStringSize(new FileInfo(absolutePath).Length));
                                var ext = Path.GetExtension(absolutePath);
                                if (!string.IsNullOrEmpty(ext)) BGEditorUtility.Label("Ext:" + ext);
                            }

                            if (BGEditorUtility.Button("Select in Editor")) EditorGUIUtility.PingObject(value[0]);
                        }

                        using (BGUsingEditor.LabelWidth(48))
                        {
                            EditorGUILayout.TextField("Loader:", assetField.AssetLoader.Name, BGStyle.Editor_textField);
                        }
                    });
                });

                if (path != null)
                    BGEditorUtility.Vertical(() =>
                    {
                        using (BGUsingEditor.LabelWidth(52))
                        {
                            EditorGUILayout.TextField("Path", path, BGStyle.Editor_textField);
                            if (!string.IsNullOrEmpty(fullPath)) EditorGUILayout.TextField("Full Path", fullPath, BGStyle.Editor_textField);
                            else GUILayout.TextField("Asset can not be found", BGStyle.Attention);
                        }
                    });
            });
        }

        protected abstract string CanBeResolved(UnityEngine.Object o);

        private void CheckIfAvailable(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string newPath)
        {
            //try to resolve as chosen type
//            var assetType = typeof(T);
//            var obj = loader.Load<T>(newPath);
//            if (obj == null) obj = loaderManager.TryToLoad<T>(newPath);
            var obj = Load(loaderManager, loader, newPath);
            BGEditorUtility.ExitOkIf(obj == null || obj.Length == 0,
                "Value was set, however this asset can not be loaded as [$] asset with field loader [$] ", typeof(T), loader.GetType().Name);
        }

        public virtual T[] Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        {
            var obj = loaderManager.TryToLoadAll<T>(path, loader);
            return obj;
        }

        public static string ToStringSize(long value)
        {
            if (value == 0) return "0 Bytes";
            for (var i = Size2Label.Length - 1; i >= 0; i--)
            {
                var size2Value = Size2Label[i];
                if (value >= size2Value.Key) return ((double)value / size2Value.Key).ToString("0.00") + size2Value.Value;
            }

            return "unknown";
        }

        protected virtual void ShowValue(Rect rect, T value)
        {
            GUI.DrawTexture(rect, AssetPreview.GetAssetPreview(value));
        }

        public override AddHandler GetAddHandler()
        {
            return new BGFieldManagerUnityAssetA<T>.AddHandlerAsset();
        }
    }
}