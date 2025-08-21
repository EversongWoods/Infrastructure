/*
<copyright file="BGFieldManagerUnityObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerUnityObject : BGFieldManagerUnityAssetA<Object>
    {
        //for complex objects only
        private static readonly BGUnityObjectCache complexCache = new BGUnityObjectCache();

        public override string SupportedFileFormats => "";

        //used for field config editing only!
        private BGFieldUnityObject lastConfigField;
        private string assetType;
        private readonly BGEditorUtility.ResetControl resetControl = new BGEditorUtility.ResetControl();
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            //copy paste from base class
            var assetField = (BGFieldUnityObject)field;

            var loaderManager = BGAssetLoaderManagerA.GetShared(assetField.AssetLoader);
            loaderManager.BeforeEdit(assetField.AssetLoader);

            var path = assetField.GetStoredValue(entity.Index);
            BGObjectWithAttributes valueWithAttributes = null;
            string buttonCaption;
            if (!string.IsNullOrEmpty(path))
            {
                buttonCaption = path;
                valueWithAttributes = LoadWithAttributes(loaderManager, assetField.AssetLoader, path);
                //value
                if (valueWithAttributes != null)
                {
                    buttonCaption = loaderManager.GetButtonValue(buttonCaption, valueWithAttributes.obj, assetField.AssetLoader);
                    if (valueWithAttributes.location.Location == BGFieldUnityObject.AssetLocationEnum.Complex && BGEditorPrefs.SubAssets == 1)
                        buttonCaption = valueWithAttributes.location.SubAssetPath;
                }
            }
            else buttonCaption = "[None]";


            //show value
            Rect buttonRect;
            var buttonPressed = false;
            if (valueWithAttributes == null || valueWithAttributes.obj == null)
            {
                buttonPressed = ShowNotLoadedButton(path, fieldContext);
                buttonRect = GUILayoutUtility.GetLastRect();
            }
            else
                BGEditorUtility.ButtonWithPreview(fieldContext, out buttonRect, () =>
                {
                    buttonPressed = GUILayout.Button(
                        buttonCaption,
                        GetButtonStyle(valueWithAttributes, assetField, fieldContext),
                        fieldContext.Options
                    );
                    buttonRect = GUILayoutUtility.GetLastRect();
                }, newRect =>
                {
                    GUI.Label(new Rect(newRect) { height = fieldContext.Height }, "", BGSpriteEditor.GetBackStyle());
                    var previewRect = BGEditorUtility.AddPadding(newRect, 2);
                    ShowValue(previewRect, valueWithAttributes.obj);
                    BGEditorUtility.DragStart(previewRect, valueWithAttributes.parentObject != null ? valueWithAttributes.parentObject : valueWithAttributes.obj);
                    DetectMouseClick(valueWithAttributes.obj, loaderManager, path, assetField, entity, previewRect);
                });


            //drag n drop
            BGEditorUtility.DragArea<Object>(buttonRect, obj => { OnDragValue(context, assetField, entity, obj, loaderManager); });


            if (!buttonPressed) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);

            Open(field, entity);

            if (valueWithAttributes == null || valueWithAttributes.obj == null || valueWithAttributes.parentObject == null)
            {
                //standard small popup
                Popup(context, entity, assetField, valueWithAttributes?.obj, path, loaderManager);
            }
            else ShowComplexPopup(assetField, loaderManager, entity, context, valueWithAttributes.location.AssetPath, valueWithAttributes.location.SubAssetPath);
        }

        private BGObjectWithAttributes LoadWithAttributes(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var location = new BGFieldUnityObject.AssetLocation(path);
            BGObjectWithAttributes result;
            if (location.Location == BGFieldUnityObject.AssetLocationEnum.Single) result = new BGObjectWithAttributes(Load(loaderManager, loader, path), null, location);
            else result = Load(loaderManager, loader, location);

            return result;
        }

        protected override void OnDragValue(BGEntityViewContext context, BGFieldUnityAssetA<Object> field, BGEntity entity, Object obj, BGAssetLoaderManagerA loaderManager)
        {
            if (obj is SceneAsset) BGEditorUtility.Exit("Unity scenes are not supported because they are not Unity assets!");

            var assetField = (BGFieldUnityObject)field;

            //single value
            string assetPath = null;
            try
            {
                assetPath = loaderManager.ResolvePath(field.AssetLoader, obj);
            }
            catch (Exception e)
            {
                BGEditorUtility.Exit("This object path can not be resolved with field's loader= $. Error: $", field.AssetLoader.Name, e.Message);
            }

            var canBeAssigned = CanBeAssigned(assetField, obj) == null;

            if (canBeAssigned)
            {
                //check if it's single or complex
                var assetDatabasePath = AssetDatabase.GetAssetPath(obj);
                var parentObject = AssetDatabase.LoadAssetAtPath<Object>(assetDatabasePath);
                if (!Equals(parentObject, obj))
                {
                    var assetLocation = new BGFieldUnityObject.AssetLocation(BGFieldUnityObject.AssetLocationEnum.Complex, assetPath, obj.name);
                    field.SetStoredValue(entity.Index, assetLocation.FullPath);
                }
                else field.SetStoredValue(entity.Index, assetPath);

                context.SetLastUpdatedFieldId(field.Id);
                CheckIfAvailable(loaderManager, field.AssetLoader, assetPath, assetField);
                GUIUtility.ExitGUI();
            }
            else
                //complex
                ShowComplexPopup(assetField, loaderManager, entity, context, assetPath, null);
        }

        protected override void OnFileChosen(EditorWindow popup, BGEntityViewContext context, BGFieldUnityAssetA<Object> assetField,
            BGEntity entity, BGAssetLoaderManagerA loaderManager, string newPath)
        {
            var field = (BGFieldUnityObject)assetField;

            var asset = loaderManager.TryToLoad<Object>(newPath, assetField.AssetLoader);
            if (asset != null)
                if (CanBeAssigned(field, asset) != null)
                {
                    //wrong type- try to load sub-assets
                    ShowComplexPopup(field, loaderManager, entity, context, newPath, null);
                    return;
                }

            context.SetLastUpdatedFieldId(assetField.Id);
            assetField.SetStoredValue(entity.Index, newPath);

            if (popup != null) popup.Close();
            CheckIfAvailable(loaderManager, field.AssetLoader, newPath, field);
        }


        private void ShowComplexPopup(BGFieldUnityObject assetField, BGAssetLoaderManagerA loaderManager, BGEntity entity, BGEntityViewContext context, string assetPath, string currentValue)
        {
            var assetType = assetField.AssetType;

            var mainAsset = loaderManager.TryToLoad<Object>(assetPath, assetField.AssetLoader);
            BGEditorUtility.ExitIf(mainAsset == null, "Can not find main asset with path(address):" + assetPath);

            var allObjects = AssetDatabase.LoadAllAssetRepresentationsAtPath(AssetDatabase.GetAssetPath(mainAsset));
            BGEditorUtility.ExitIf(allObjects == null || allObjects.Length == 0, "Can not find any object to assign to this field");
            var assignableObjects = new List<Object>();
            foreach (var o in allObjects)
            {
                if (assetType != null)
                    if (assetType != o.GetType())
                        if (!assetField.AllowSubclasses || !o.GetType().IsSubclassOf(assetType))
                            //not acceptable type
                            continue;

                assignableObjects.Add(o);
            }

            BGEditorUtility.ExitIf(assignableObjects.Count == 0, "Can not find any object to assign to this field. Accepted type="
                                                                 + (assetType == null ? "Not known" : assetType.FullName));

            var storedValue = assetField.GetStoredValue(entity.Index);
            var valueWithAttributes = LoadWithAttributes(loaderManager, assetField.AssetLoader, storedValue);
            var transferFocus = new BGTableFocusController.TransferFocus();
            BGUnityObjectChooser.Show(assignableObjects, assetPath, currentValue,
                popup => { PopupGui(context, assetField, entity, valueWithAttributes?.obj, storedValue, loaderManager, popup, transferFocus); }, selectedObject =>
                {
                    var assetLocation = new BGFieldUnityObject.AssetLocation(BGFieldUnityObject.AssetLocationEnum.Complex, assetPath, selectedObject.name);
                    var fullPath = assetLocation.FullPath;
                    assetField.SetStoredValue(entity.Index, fullPath);

                    context.SetLastUpdatedFieldId(assetField.Id);
                    CheckIfAvailable(loaderManager, assetField.AssetLoader, fullPath, assetField);
                });
        }

        public override Object Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (cache.Get(path, loader, out var result)) return result;
            var obj = loaderManager.TryToLoad<Object>(path, loader);
            cache.Add(loader, path, obj);
            return obj;
        }

        public BGObjectWithAttributes Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, BGFieldUnityObject.AssetLocation location)
        {
            var fullPath = location.FullPath;
            if (complexCache.Get(fullPath, loader, out var result)) return result;
            BGObjectWithAttributes obj = null;

            var parent = loaderManager.TryToLoad<Object>(location.AssetPath, loader);
            if (parent != null)
            {
                var objects = loaderManager.TryToLoadAll<Object>(location.AssetPath, loader);
                if (objects != null)
                    foreach (var o in objects)
                    {
                        if (!string.Equals(o.name, location.SubAssetPath)) continue;
                        obj = new BGObjectWithAttributes(o, parent, location);
                        cache.Add(loader, fullPath, o);
                        break;
                    }
            }

            return obj;
        }

        protected override void CheckIfAvailable(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string newPath)
        {
            CheckIfAvailable(loaderManager, loader, newPath, null);
        }

        private void CheckIfAvailable(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string newPath, BGFieldUnityObject assetField)
        {
            //try to resolve as chosen type
            var obj = LoadWithAttributes(loaderManager, loader, newPath);
            BGEditorUtility.ExitOkIf(obj == null || obj.obj == null,
                "Value was set, however chosen asset can not be resolved as [$] object with chosen field loader [$] ",
                assetField == null || assetField.AssetType == null ? "UnityEngine.Object" : assetField.AssetType.FullName,
                loader.GetType().Name
            );
        }


        protected override string CanBeAssigned(BGFieldUnityAssetA<Object> assetField, Object o)
        {
            var typedField = (BGFieldUnityObject)assetField;
            var objectType = typedField.AssetType;
            if (objectType == null) return null;

            if (objectType != o.GetType())
            {
                if (!typedField.AllowSubclasses) return "Assets of type " + o.GetType().FullName + " can not be assigned to this field. This field accepts type " + objectType.FullName + " only";

                if (!o.GetType().IsSubclassOf(objectType))
                    return "Assets of type " + o.GetType().FullName + " can not be assigned to this field. This field accepts type " + objectType.FullName
                           + " and all it's subclasses only";
            }

            return null;
        }

        protected GUIStyle GetButtonStyle(BGObjectWithAttributes value, BGFieldUnityAssetA<Object> assetField, BGFieldViewContext fieldContext)
        {
            if (value.parentObject != null)
            {
                var typedField = (BGFieldUnityObject)assetField;
                if (!typedField.CanBeAssigned(value.obj)) return fieldContext.Last ? BGStyle.CellButtonWithArrowInvalid : BGStyle.CellButtonWithArrowInvalidLB;
                return fieldContext.Last ? BGStyle.CellButtonWithArrow : BGStyle.CellButtonWithArrowLB;
            }

            return GetButtonStyle(value.obj, assetField, fieldContext);
        }

        protected override GUIStyle GetButtonStyle(Object value, BGFieldUnityAssetA<Object> assetField, BGFieldViewContext fieldContext)
        {
            var typedField = (BGFieldUnityObject)assetField;
            if (!typedField.CanBeAssigned(value)) return fieldContext.Last ? BGStyle.CellButtonInvalid : BGStyle.CellButtonInvalidLB;

            return base.GetButtonStyle(value, assetField, fieldContext);
        }

        protected override void OnConfigEdit(BGFieldUnityAssetA<Object> typed)
        {
            var typedField = (BGFieldUnityObject)typed;
            if (lastConfigField != typedField)
            {
                lastConfigField = typedField;
                assetType = lastConfigField.AssetType == null ? "" : lastConfigField.AssetType.FullName;
            }

            resetControl.OnGui();
            
            BGEditorUtility.Horizontal(() =>
            {
                ShowAssetType(resetControl, assetType, s => assetType = s);

                if (!BGEditorUtility.Button("Change", 60)) return;

                if (string.IsNullOrEmpty(assetType)) typedField.AssetType = null;
                else
                {
                    var type = BGUtil.GetType(assetType);
                    if (!BGEditorUtility.CatchException(() => CheckType(type, assetType))) typedField.AssetType = type;
                    else return;
                }

                BGEditorUtility.ExitOk("Changed successfully");
            });

            typedField.AllowSubclasses = EditorGUILayout.Toggle(
                new GUIContent("Allow subclasses", "if set to true and 'Asset type' is not null, " +
                                                   "it indicates that subclasses of Asset type is also acceptable as field values"),
                typedField.AllowSubclasses, BGStyle.Editor_Toggle);
        }

        public static void CheckType(Type type, string typeName)
        {
            if (type == null) throw new BGException("Can not find type $", typeName);
            if (!type.IsSubclassOf(typeof(Object))) throw new BGException("Type $ is not a subclass of UnityEngine.Object type!", typeName);
        }

        public override AddHandler GetAddHandler() => new AddHandlerAssetObject();

        internal static void ShowAssetType(BGEditorUtility.ResetControl resetControl, string value, Action<string> setter)
        {
                using (BGUsingEditor.LabelWidth(130)) BGEditorUtility.TextField(
                    new GUIContent("Asset type (optional)", "Type constraint for field values. Must derive from UnityEngine.Object"), value, setter);
                if (!BGEditorUtility.Button("Select", 60)) return;

                BGFieldManagerUnityObjectRuntimeClasses.Show(type =>
                {
                    setter(type.FullName);
                    resetControl?.RequestReset();
                }, value);
                /*
                BGEditorUtility.GetRuntimeTypesMenu(type => type.IsClass && !type.IsAbstract && typeof(Object).IsAssignableFrom(type),
                    type => value == type.FullName, type =>
                    {
                        setter(type.FullName);
                        resetControl?.RequestReset();
                    }).ShowAsContext();
        */
        }

        private class AddHandlerAssetObject : AddHandlerAsset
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

                var fieldUnityObject = (BGFieldUnityObject)field;
                fieldUnityObject.AssetType = BGUtil.GetType(typeName);
                fieldUnityObject.AllowSubclasses = allowSubclasses;
            }
        }

        public class BGObjectWithAttributes
        {
            public readonly Object obj;
            public readonly Object parentObject;
            public readonly BGFieldUnityObject.AssetLocation location;

            public BGObjectWithAttributes(Object obj, Object parentObject, BGFieldUnityObject.AssetLocation location)
            {
                this.obj = obj;
                this.parentObject = parentObject;
                this.location = location;
            }
        }
    }
}