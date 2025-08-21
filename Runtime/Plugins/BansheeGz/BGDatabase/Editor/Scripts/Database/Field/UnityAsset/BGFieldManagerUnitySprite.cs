/*
<copyright file="BGFieldManagerUnitySprite.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerUnitySprite : BGFieldManagerUnityAssetA<Sprite>
    {
        private readonly BGSpriteEditors spriteEditors = new BGSpriteEditors();

        public override string SupportedFileFormats => "psd,tiff,jpg,tga,png,gif,bmp,iff,pict,spriteatlas,psb";

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            //copy paste from base class
            var assetField = (BGFieldUnitySprite)field;

            var loaderManager = BGAssetLoaderManagerA.GetShared(assetField.AssetLoader);
            loaderManager.BeforeEdit(assetField.AssetLoader);

            var path = assetField.GetStoredValue(entity.Index);
            var value = string.IsNullOrEmpty(path) ? null : LoadWithAttributes(loaderManager, assetField.AssetLoader, path);

            //show value
            var buttonPressed = value == null
                ? spriteEditors.ShowNoValue(context, fieldContext, assetField, loaderManager, entity, out var buttonRect)
                : value.editor.ShowValue(context, fieldContext, assetField, loaderManager, entity, value, out buttonRect);

            //drag n drop
            BGEditorUtility.DragArea<Object>(buttonRect, obj => OnDragValue(context, assetField, entity, obj, loaderManager));


            if (!buttonPressed) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);

            Open(field, entity);

            var transferFocus = new BGTableFocusController.TransferFocus();
            if (value == null || !value.editor.ManageButtonClick || value.parentObject == null)
            {
                Popup(context, entity, assetField, value?.sprite, path, loaderManager);
            }
            else
                value.editor.ChoseSpriteByParent(value.parentObject, value.sprite, context, assetField, entity, loaderManager, value.location.AssetPath,
                    popup => PopupGui(context, assetField, entity, value.sprite, path, loaderManager, popup, transferFocus));
        }


        protected override void ShowValue(Rect rect, Sprite value) =>
            BGSpriteEditor.ShowValueWithAspectRatio(rect, value, false, (int)rect.height, false, true);


        protected override void SelectObjectInEditor(Sprite value, string path, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA assetFieldAssetLoader)
        {
            if (string.IsNullOrEmpty(path)) return;
            var location = new BGFieldUnitySprite.SpriteLocation(path);
            switch (location.Location)
            {
                case BGFieldUnitySprite.LocationEnum.Single:
                case BGFieldUnitySprite.LocationEnum.Multiple:
                    EditorGUIUtility.PingObject(value);
                    break;
                case BGFieldUnitySprite.LocationEnum.SpriteAtlas:
                    var targetAsset = GetTargetAsset(value, path, loaderManager, assetFieldAssetLoader);
                    if (targetAsset == null) return;
                    EditorGUIUtility.PingObject(targetAsset);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected override string GetAssetPath(Sprite value, string path, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA assetFieldAssetLoader)
        {
            var targetAsset = GetTargetAsset(value, path, loaderManager, assetFieldAssetLoader);
            return targetAsset == null ? null : AssetDatabase.GetAssetPath(targetAsset);
        }

        private static Object GetTargetAsset(Sprite value, string path, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA assetFieldAssetLoader)
        {
            var location = new BGFieldUnitySprite.SpriteLocation(path);
            switch (location.Location)
            {
                case BGFieldUnitySprite.LocationEnum.Single:
                    return value;
                case BGFieldUnitySprite.LocationEnum.Multiple:
                    return value.texture;
                case BGFieldUnitySprite.LocationEnum.SpriteAtlas:
                    return loaderManager.TryToLoad<SpriteAtlas>(location.AssetPath, assetFieldAssetLoader);
                default:
                    throw new ArgumentOutOfRangeException("location.Location");
            }
        }

        protected override bool ShowValue(BGEntityViewContext context, BGFieldViewContext fieldContext, Sprite value, BGAssetLoaderManagerA loaderManager,
            string path,
            BGFieldUnityAssetA<Sprite> assetField, BGEntity entity, out Rect buttonRect)
        {
            throw new Exception("This method is Not supposed to be called");
        }


        protected override void OnDragValue(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> field, BGEntity entity, Object obj,
            BGAssetLoaderManagerA loaderManager) => spriteEditors.OnDragValue(context, field, entity, obj, loaderManager);


        protected override void OnFileChosen(EditorWindow popup, BGEntityViewContext context, BGFieldUnityAssetA<Sprite> assetField,
            BGEntity entity, BGAssetLoaderManagerA loaderManager, string newPath)
        {
            spriteEditors.OnFileChosen(context, assetField as BGFieldUnitySprite, entity, loaderManager, newPath);
            if (popup != null) popup.Close();
        }


        public override Sprite Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        {
            var spriteWithAttributes = LoadWithAttributes(loaderManager, loader, path);
            return spriteWithAttributes?.sprite;
        }

        public BGSpriteEditor.BGSpriteWithAttributes LoadWithAttributes(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        {
            var spriteLocation = new BGFieldUnitySprite.SpriteLocation(path);
            return GetEditorByLocation(spriteLocation).Load(loaderManager, loader, spriteLocation);
        }

        private BGSpriteEditor GetEditorByLocation(BGFieldUnitySprite.SpriteLocation location) => spriteEditors.GetEditor((int)location.Location);

        //================================================================================================
        //                                              edit settings
        //================================================================================================
        protected override void OnConfigEdit(BGFieldUnityAssetA<Sprite> typed)
        {
            var spriteField = typed as BGFieldUnitySprite;
            var values = Enum.GetValues(typeof(BGFieldUnitySprite.LocationConstraintEnum));
            var options = new List<string>();
            foreach (var value in values) options.Add(value.ToString());

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Location constraint", 140);

                var constraint = (int)spriteField.LocationConstraint;
                var buttonText = "";
                for (var i = 1; i < options.Count; i++)
                {
                    var option = options[i];
                    if ((constraint & (1 << (i - 1))) > 0) buttonText += ' ' + option;
                }

                if (buttonText.Length == 0) buttonText = "None";

                if (BGEditorUtility.Button(buttonText))
                {
                    var menu = new GenericMenu();
                    for (var i = 0; i < options.Count; i++)
                    {
                        var option = options[i];
                        var @on = i == 0 ? constraint == 0 : (constraint & (1 << (i - 1))) != 0;
                        menu.AddItem(new GUIContent(option), i == 0 ? constraint == 0 : @on, data =>
                        {
                            var index = (int)data;
                            if (index == 0) spriteField.LocationConstraint = 0;
                            else
                            {
                                constraint ^= 1 << (index - 1);
                                spriteField.LocationConstraint = (BGFieldUnitySprite.LocationConstraintEnum)constraint;
                            }
                        }, i);
                    }

                    menu.ShowAsContext();
                }
            });
        }
    }
}