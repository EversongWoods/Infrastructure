/*
<copyright file="BGFieldManagerUnityAssetA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGFieldManagerUnityAssetA<T> : BGFieldManagerA, BGFieldManagerA.PopupEditorI where T : Object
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

        protected static readonly CacheForAsset cache = new CacheForAsset();
        protected static readonly BGAssetLoaderManagerResources resourcesManager = new BGAssetLoaderManagerResources();
        protected static readonly BGAssetLoaderManagerAddressables addressablesManager = new BGAssetLoaderManagerAddressables();

        public abstract string SupportedFileFormats { get; }

        //================ Popup
        public event Action<object, BGField, BGEntity> OnOpen;

        public void Open(BGField field, BGEntity entity)
        {
            OnOpen?.Invoke(this, field, entity);
        }


        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGFieldUnityAssetA<T>)field;
                BGPopup.Popup("Edit loader settings", 500, 200, popup =>
                {
                    EditLoader(typed.AssetLoader.GetType(), newLoaderType =>
                    {
                        typed.AssetLoader = BGUtil.Create<BGAssetLoaderA>(newLoaderType, false);
                        GUIUtility.ExitGUI();
                    });

                    BGAssetLoaderManagerA.GetManager(typed.AssetLoader.GetType()).Edit(typed.AssetLoader);

                    OnConfigEdit(typed);
                });
            };
        }

        private static void EditLoader(Type current, Action<Type> newLoaderAction)
        {
            var loaderTypes = BGAssetLoaderA.LoaderTypes;
            var names = loaderTypes.ConvertAll(BGAttribute.GetName).ToArray();
            var index = loaderTypes.FindIndex(type => type == current);
            var newIndex = EditorGUILayout.Popup("Loader", index, names, BGStyle.Editor_MiniPopup);
            if (newIndex != index) newLoaderAction(loaderTypes[newIndex]);
        }

        protected virtual void OnConfigEdit(BGFieldUnityAssetA<T> typed)
        {
        }


        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var assetField = (BGFieldUnityAssetA<T>)field;

            BGAssetLoaderManagerA loaderManager;
            switch (assetField.AssetLoader)
            {
                case BGAssetLoaderResources _:
                    loaderManager = resourcesManager;
                    break;
                case BGAssetLoaderAddressables _:
                    loaderManager = addressablesManager;
                    break;
                default:
                    loaderManager = BGAssetLoaderManagerA.GetManager(assetField.AssetLoader.GetType());
                    break;
            }

            loaderManager.BeforeEdit(assetField.AssetLoader);

            var path = assetField.GetStoredValue(entity.Index);
            var value = string.IsNullOrEmpty(path) ? null : Load(loaderManager, assetField.AssetLoader, path);

            var buttonPressed = ShowValue(context, fieldContext, value, loaderManager, path, assetField, entity, out var buttonRect);

            //drag n drop
            BGEditorUtility.DragArea<Object>(buttonRect, obj =>
            {
                OnDragValue(context, assetField, entity, obj, loaderManager);
            });


            if (!buttonPressed) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);
            // BGEditorUtility.ResetHotControl();
            // BGEditorUtility.ResetKeyboardControl();


            Open(field, entity);
            
            Popup(context, entity, assetField, value, path, loaderManager);
        }

        protected void Popup(BGEntityViewContext context, BGEntity entity, BGFieldUnityAssetA<T> assetField, T value, string path, BGAssetLoaderManagerA loaderManager)
        {
            var transferFocus = new BGTableFocusController.TransferFocus();
            var window = BGPopup.GetPopup("Asset details", popup =>
            {
                PopupGui(context, assetField, entity, value, path, loaderManager, popup, transferFocus);
            }, null, w => BGEditorUtility.SaveWindowPosition(w, BGEditorPrefs.WindowPositionAssetKey));
            BGEditorUtility.ShowWindowWithPosition(window, BGEditorPrefs.WindowPositionAssetKey, 600, 165);
        }

        protected void PopupGui(BGEntityViewContext context, BGFieldUnityAssetA<T> assetField, BGEntity entity, T value, string path, BGAssetLoaderManagerA loaderManager,
            EditorWindow window, BGTableFocusController.TransferFocus transferFocus)
        {
            if (entity == null || entity.IsDeleted || assetField.IsDeleted)
            {
                BGEditorUtility.HelpBox("Window content is outdated", MessageType.Error);
                return;
            }

            var fullPath = value != null ? GetAssetPath(value, path, loaderManager, assetField.AssetLoader) : null;
            BGEditorUtility.Horizontal(() =>
            {
                var rect = GUILayoutUtility.GetRect(150, 150, BGEditorUtility.GetOptions(150, 150));

                if (value != null) ShowValue(rect, value);
                else GUI.Label(rect, "No value", BGStyle.Attention);

                BGEditorUtility.Vertical(() =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        using (BGUsingEditor.DisableGUI(value == null && path == null))
                        {
                            if (BGEditorUtility.Button("Clear value"))
                            {
                                context.SetLastUpdatedFieldId(assetField.Id);
                                assetField.SetStoredValue(entity.Index, null);
                                window.Close();
                            }
                        }

                        if (assetField.AssetLoader is BGAssetLoaderAddressables)
                        {
                            if (BGEditorUtility.Button(new GUIContent("Update cache",
                                    "Addressables system may use folders. " +
                                    "If folders are used we build a cache for retrieving assets. " +
                                    "Building a cache could be very expensive operation. " +
                                    "Press this button to re-build the cache manually"
                                ))
                            ) UpdateCache();
                        }
                        else if (loaderManager is BGAssetLoaderManagerA.UpdatableCache updatable && BGEditorUtility.Button("Update cache")) updatable.Update();

                        // GUILayout.Space(1);
                        if (BGEditorUtility.Button("Select in Editor")) SelectObjectInEditor(value, path, loaderManager, assetField.AssetLoader);

                        GUILayout.Space(1);
                        if (BGEditorUtility.Button("Choose"))
                        {
                            window.Close();
                            loaderManager.ChosePath(assetField.AssetLoader, SupportedFileFormats, newPath =>
                            {
                                OnFileChosen(window, context, assetField, entity, loaderManager, newPath);
                            });
                        }
                    });

                    if (value != null)
                    {
                        BGEditorUtility.Label("Type: " + value.GetType().Name);
                        var absolutePath = BGEditorUtility.GetAbsolutePath(fullPath);
                        if (File.Exists(absolutePath))
                        {
                            BGEditorUtility.Label("Size: " + ToStringSize(new FileInfo(absolutePath).Length));
                            var ext = Path.GetExtension(absolutePath);
                            if (!string.IsNullOrEmpty(ext)) BGEditorUtility.Label("Ext: " + ext);
                        }
                    }

                    transferFocus.Start();
                    EditorGUILayout.TextField("Loader", assetField.AssetLoader.Name, BGStyle.Editor_textField);
                    transferFocus.End();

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
            });
        }

        private void UpdateCache()
        {
            BGEditorUtility.CatchException(() =>
            {
                var addressablesDelegate = BGAssetLoaderManagerAddressables.DelegateManager;
                if (addressablesDelegate == null) throw new BGException("Addressables plugin is not installed or outdated");
                var method = addressablesDelegate.GetType().GetMethod("UpdateCache", BindingFlags.Public | BindingFlags.Static);
                if (method == null) throw new BGException("Addressables plugin is outdated. Please, upgrade to plugin version 1.2 at least!");
                method.Invoke(null, null);
                EditorUtility.DisplayDialog("Information", "Cache is updated!", "Ok");
            });
        }

        protected virtual void SelectObjectInEditor(T value, string path, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA assetFieldAssetLoader)
        {
            if (value == null) return;
            EditorGUIUtility.PingObject(value);
        }

        protected virtual string GetAssetPath(T value, string path, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA assetFieldAssetLoader)
        {
            return AssetDatabase.GetAssetPath(value);
        }


        protected virtual bool ShowValue(BGEntityViewContext context, BGFieldViewContext fieldContext, T value, BGAssetLoaderManagerA loaderManager, string path, BGFieldUnityAssetA<T> assetField,
            BGEntity entity,
            out Rect buttonRect)
        {
            var buttonPressed = false;
            if (value == null)
            {
                buttonPressed = ShowNotLoadedButton(path, fieldContext);
                buttonRect = GUILayoutUtility.GetLastRect();
            }
            else
                BGEditorUtility.ButtonWithPreview(fieldContext, out buttonRect, () =>
                {
                    buttonPressed = GUILayout.Button(loaderManager.GetButtonValue(path, value, assetField.AssetLoader), GetButtonStyle(value, assetField, fieldContext), fieldContext.Options);
                }, newRect =>
                {
                    GUI.Label(new Rect(newRect) { height = fieldContext.Height }, "", BGSpriteEditor.GetBackStyle());
                    var previewRect = BGEditorUtility.AddPadding(newRect, 2);
                    ShowValue(previewRect, value);
                    BGEditorUtility.DragStart(previewRect, value);
                    DetectMouseClick(value, loaderManager, path, assetField, entity, previewRect);
                });

            return buttonPressed;
        }

        public void DetectMouseClick(T value, BGAssetLoaderManagerA loaderManager, string path, BGFieldUnityAssetA<T> assetField, BGEntity entity, Rect previewRect)
        {
            BGAssetMouseClickDetector.Process(previewRect, entity, assetField, () =>
            {
                SelectObjectInEditor(value, path, loaderManager, assetField.AssetLoader);
            });
        }

        protected virtual GUIStyle GetButtonStyle(T value, BGFieldUnityAssetA<T> assetField, BGFieldViewContext fieldContext)
        {
            if (value == null) return fieldContext.Last ? BGStyle.CellButtonNoValue : BGStyle.CellButtonNoValueLB;

            return fieldContext.Last ? BGStyle.CellButton : BGStyle.CellButtonLB;
        }

        protected virtual void OnDragValue(BGEntityViewContext context, BGFieldUnityAssetA<T> field, BGEntity entity, Object obj, BGAssetLoaderManagerA loaderManager)
        {
            BGEditorUtility.ExitIf(!(obj is T),
                "This object can not be assigned to this field. Required type is $, actual type is $", typeof(T).FullName, obj.GetType().FullName);

            var error = CanBeAssigned(field, obj);
            BGEditorUtility.ExitIf(error != null, error);

            string assetPath = null;
            try
            {
                assetPath = loaderManager.ResolvePath(field.AssetLoader, obj);
            }
            catch (Exception e)
            {
                BGEditorUtility.Exit("This object path can not be resolved with field's loader= $. Error: $", field.AssetLoader.Name, e.Message);
            }

            field.SetStoredValue(entity.Index, assetPath);
            context.SetLastUpdatedFieldId(field.Id);
            CheckIfAvailable(loaderManager, field.AssetLoader, assetPath);
            GUIUtility.ExitGUI();
        }

        protected virtual void OnFileChosen(EditorWindow popup, BGEntityViewContext context, BGFieldUnityAssetA<T> assetField, BGEntity entity, BGAssetLoaderManagerA loaderManager, string newPath)
        {
            var obj = Load(loaderManager, assetField.AssetLoader, newPath);
            if (obj != null)
            {
                var error = CanBeAssigned(assetField, obj);
                BGEditorUtility.ExitIf(error != null, error);
            }

            context.SetLastUpdatedFieldId(assetField.Id);
            assetField.SetStoredValue(entity.Index, newPath);

            CheckIfAvailable(loaderManager, assetField.AssetLoader, newPath);
        }

        protected virtual string CanBeAssigned(BGFieldUnityAssetA<T> assetField, Object o)
        {
            return null;
        }

        protected virtual void CheckIfAvailable(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string newPath)
        {
            //try to resolve as chosen type
            var obj = Load(loaderManager, loader, newPath);
            BGEditorUtility.ExitOkIf(obj == null,
                "Value was set, however this asset can not be loaded as [$] asset with field loader [$]", typeof(T), loader.GetType().Name);
        }

        public virtual T Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (cache.Get(path, loader, out var result)) return result;
            var obj = loaderManager.TryToLoad<T>(path, loader);
            cache.Add(loader, path, obj);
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
            if (value == null) return;
            var assetPreview = AssetPreview.GetAssetPreview(value);
            if (assetPreview == null) assetPreview = AssetPreview.GetMiniThumbnail(value);
            GUI.DrawTexture(rect, assetPreview);
        }

        public override AddHandler GetAddHandler()
        {
            return new AddHandlerAsset();
        }

        internal class AddHandlerAsset : AddHandler
        {
            private BGAssetLoaderA loader;

            public AddHandlerAsset()
            {
                Reset();
            }

            protected virtual void Reset()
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
            }

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                EditLoader(loader.GetType(), newLoader => loader = BGUtil.Create<BGAssetLoaderA>(newLoader, false));
                BGAssetLoaderManagerA.GetManager(loader.GetType()).Edit(loader);
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                BeforeAdd();
                var field = BGUtil.Create<BGField>(fieldType, false, meta, name) as BGAssetLoaderA.WithLoaderI;
                field.AssetLoader = loader;
                OnAdd(field);
                Save();
                Reset();
            }

            protected virtual void BeforeAdd()
            {
            }

            protected virtual void OnAdd(BGAssetLoaderA.WithLoaderI field)
            {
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

        public static bool ShowNotLoadedButton(string path, BGFieldViewContext fieldContext)
        {
            string message;
            GUIStyle style;
            if (string.IsNullOrEmpty(path))
            {
                message = "None";
                style = fieldContext.Last ? BGStyle.CellButtonNoValue : BGStyle.CellButtonNoValueLB;
            }
            else
            {
                message = "None[not loaded]";
                style = fieldContext.Last ? BGStyle.CellButtonInvalid : BGStyle.CellButtonInvalidLB;
            }

            return GUILayout.Button(message, style, fieldContext.Options);
        }

        protected internal class CacheForAsset
        {
            private readonly double Period = Random.Range(1.4f, 1.6f);
            private Dictionary<string, T> path2SpriteResources = new Dictionary<string, T>();
            private Dictionary<string, T> path2SpriteAddressables = new Dictionary<string, T>();
            private Dictionary<string, T> path2SpriteOther = new Dictionary<string, T>();

            private double lastUpdated;

            public bool Obsolete => EditorApplication.timeSinceStartup > lastUpdated + Period;

            public CacheForAsset()
            {
            }

            public CacheForAsset(double period)
            {
                Period = period;
            }

            internal bool Get(string fullPath, BGAssetLoaderA loader, out T result)
            {
                if (Obsolete) Clear();
                T data;
                var dict = GetDict(loader);
                return dict.TryGetValue(fullPath, out result);
            }

            private Dictionary<string, T> GetDict(BGAssetLoaderA loader)
            {
                Dictionary<string, T> dict;
                switch (loader)
                {
                    case BGAssetLoaderResources _:
                        dict = path2SpriteResources;
                        break;
                    case BGAssetLoaderAddressables _:
                        dict = path2SpriteAddressables;
                        break;
                    default:
                        dict = path2SpriteOther;
                        break;
                }

                return dict;
            }

            public void Clear()
            {
                lastUpdated = EditorApplication.timeSinceStartup;
                path2SpriteResources.Clear();
                path2SpriteAddressables.Clear();
                path2SpriteOther.Clear();
            }

            public void Add(BGAssetLoaderA loader, string fullPath, T asset)
            {
                var dict = GetDict(loader);
                dict[fullPath] = asset;
            }
        }
    }
}