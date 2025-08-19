/*
<copyright file="BGSpriteEditor.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGSpriteEditor
    {
        public virtual bool ManageButtonClick => false;

        public abstract void OnDrag(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> field, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath);
        public abstract void OnFileChosen(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> field, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath);

        public virtual void ChoseSpriteByParent(Object parent, Sprite current, BGEntityViewContext context, BGFieldUnityAssetA<Sprite> assetField, BGEntity entity, BGAssetLoaderManagerA loaderManager,
            string locationAssetPath,
            Action<BGPopup> additionalGui)
        {
            throw new NotImplementedException();
        }


        public bool ShowValue(BGEntityViewContext context, BGFieldViewContext fieldContext, BGFieldUnityAssetA<Sprite> assetField,
            BGAssetLoaderManagerA loaderManager, BGEntity entity,
            BGSpriteWithAttributes value,
            out Rect buttonRect)
        {
            var isLast = fieldContext.Last;
            bool buttonPressed;
            if (value == null)
            {
                //path is not set
                buttonPressed = GUILayout.Button("None", isLast ? BGStyle.CellButtonNoValue : BGStyle.CellButtonNoValueLB, fieldContext.Options);
                buttonRect = GUILayoutUtility.GetLastRect();
            }
            else if (value.sprite == null)
            {
                //path is set, but value can not be loaded
                if (value.parentObject == null)
                    //parent object is absent or can not be loaded
                    buttonPressed = GUILayout.Button("None[not loaded]",
                        isLast ? BGStyle.CellButtonInvalid : BGStyle.CellButtonInvalidLB, fieldContext.Options);
                else
                    //parent object can be loaded
                    buttonPressed = GUILayout.Button("None[not loaded]",
                        isLast ? BGStyle.CellButtonWithArrowInvalid : BGStyle.CellButtonWithArrowInvalidLB, fieldContext.Options);

                buttonRect = GUILayoutUtility.GetLastRect();
            }
            else
            {
                //value is found
                var style = value.parentObject == null
                    ? isLast
                        ? BGStyle.CellButton
                        : BGStyle.CellButtonLB
                    : isLast
                        ? BGStyle.CellButtonWithArrow
                        : BGStyle.CellButtonWithArrowLB;
                var message = loaderManager.GetButtonValue(value.location.FullPath, value.sprite, assetField.AssetLoader);
                if (value.location.Location != BGFieldUnitySprite.LocationEnum.Single && BGEditorPrefs.SubAssets == 1) message = value.location.SubAssetPath;


                float previewRectSize;
                if (fieldContext.Height > fieldContext.Width - BGEditorUtility.MinColumnWidth) previewRectSize = fieldContext.Width - BGEditorUtility.MinColumnWidth;
                else previewRectSize = fieldContext.Height;

                //Button
                buttonPressed = GUILayout.Button(message, style, BGEditorUtility.GetOptions(fieldContext.Width - previewRectSize, fieldContext.Height));
                // GUILayoutUtility.GetRect(fieldContext.Width - previewRectSize, fieldContext.Height, BGEditorUtility.GetOptions(fieldContext.Width - previewRectSize, fieldContext.Height));
                buttonRect = GUILayoutUtility.GetLastRect();

                //Preview
                var rect = GUILayoutUtility.GetRect(previewRectSize, previewRectSize, BGEditorUtility.GetOptions(previewRectSize, previewRectSize));
                ShowValueWithAspectRatio(rect, value.sprite, true, (int)fieldContext.Height, true, false, GetFilterMode(value.sprite));
                DragStart(rect, value);
                BGAssetMouseClickDetector.Process(rect, entity, assetField, () =>
                {
                    SelectObjectInEditor(value, value.location.FullPath, loaderManager, assetField.AssetLoader);
                });
            }

            return buttonPressed;
        }

        protected virtual void SelectObjectInEditor(BGSpriteWithAttributes value, string path, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA assetFieldAssetLoader)
        {
            if (value == null || value.sprite == null || string.IsNullOrEmpty(path)) return;
            EditorGUIUtility.PingObject(value.sprite);
        }

        protected virtual void DragStart(Rect rect, BGSpriteWithAttributes value)
        {
            BGEditorUtility.DragStart(rect, value.sprite);
        }

        public static void ShowValueWithAspectRatio(Rect rect, Sprite value, bool addPadding, int fullHeight, bool whiteBackground, bool border = false, FilterMode filterMode = FilterMode.Bilinear)
        {
            if (!BGEditorUtility.EventIsRepaint) return;

            var paddedRect = addPadding ? BGEditorUtility.AddPadding(rect) : rect;
            var width = value.rect.width;
            var height = value.rect.height;
            var realRect = paddedRect;
            var widthNotEqualHeight = Math.Abs(width - height) > 0.1f;
            if (widthNotEqualHeight)
            {
                if (width > height)
                {
                    var ratio = height / width;
                    realRect.height *= ratio;
                    realRect.y += (paddedRect.height - realRect.height) * .5f;
                }
                else
                {
                    var ratio = width / height;
                    realRect.width *= ratio;
                    realRect.x += (paddedRect.width - realRect.width) * .5f;
                }
            }


            //background
            if (whiteBackground) GUI.Label(new Rect(rect) { height = fullHeight }, "", GetBackStyle());

            if (widthNotEqualHeight && border) GUI.Label(realRect, "", BGStyle.Border);

            ShowValue(realRect, value, filterMode);
        }

        public virtual FilterMode GetFilterMode(Sprite sprite, Object parentObject = null)
        {
            var result = FilterMode.Bilinear;
            var path = parentObject == null ? AssetDatabase.GetAssetPath(sprite) : AssetDatabase.GetAssetPath(parentObject);
            if (!string.IsNullOrEmpty(path))
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null) result = BGEditorUtility.ProperFilterMode((int)importer.filterMode);
            }

            return result;
        }

        public static void ShowValue(Rect rect, Sprite value, FilterMode filterMode = FilterMode.Bilinear)
        {
            if (value == null) return;

            if (value.packed && value.packingMode == SpritePackingMode.Tight)
            {
                //tight sprite
                var previewTexture = AssetPreview.GetAssetPreview(value);
                if (previewTexture != null)
                {
                    if (previewTexture.filterMode != filterMode) previewTexture.filterMode = filterMode;
                    GUI.DrawTextureWithTexCoords(rect, previewTexture, new Rect(0, 0, 1, 1));
                    return;
                }

                // sprite is tightly packed - we can not extract UV here 
                if (value.texture != null) GUI.DrawTexture(rect, value.texture);
                return;
            }


            if (value.texture == null) return;
            try
            {
                var textureRect = value.textureRect;
                var normalizedRect = Normalize(textureRect, value.texture.width, value.texture.height);
                GUI.DrawTextureWithTexCoords(rect, value.texture, normalizedRect);
            }
            catch
            {
                var miniThumbnail = AssetPreview.GetMiniThumbnail(value);
                if (miniThumbnail != null) GUI.DrawTexture(rect, miniThumbnail);
            }
        }

        private static Rect Normalize(Rect valueRect, int textureWidth, int textureHeight)
        {
            return new Rect(valueRect.x / textureWidth, valueRect.y / textureHeight, valueRect.width / textureWidth, valueRect.height / textureHeight);
        }

        protected virtual string GetSpriteName(Sprite sprite)
        {
            return sprite.name;
        }

        public abstract BGSpriteWithAttributes Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, BGFieldUnitySprite.SpriteLocation location);

        protected void CheckIfAvailable(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string newPath)
        {
            //try to resolve as chosen type
            var obj = Load(loaderManager, loader, new BGFieldUnitySprite.SpriteLocation(newPath));
            BGEditorUtility.ExitOkIf(obj == null || obj.sprite == null,
                "Value was set, however this asset can not be loaded as [$] asset with field loader [$]", typeof(Sprite), loader.GetType().Name);
        }

        public static BGFieldUnitySprite GetSpriteField(BGMetaEntity meta)
        {
            return meta.FindField(field => field is BGFieldUnitySprite) as BGFieldUnitySprite;
        }

        private static readonly BGFieldManagerUnitySprite spriteManager = new BGFieldManagerUnitySprite();

        public static BGSpriteWithAttributes GetSprite(BGFieldUnitySprite spriteField, BGEntity related, BGAssetLoaderManagerA spriteLoaderManager)
        {
            try
            {
                if (spriteField == null || related == null) return null;
                var path = spriteField.GetStoredValue(related.Index);
                if (string.IsNullOrEmpty(path)) return null;
                return spriteManager.LoadWithAttributes(spriteLoaderManager, spriteField.AssetLoader, path);
            }
            catch
            {
                return null;
            }
        }

        public class BGSpriteWithAttributes
        {
            public readonly Sprite sprite;
            public readonly BGSpriteEditor editor;
            public readonly Object parentObject;
            public readonly BGFieldUnitySprite.SpriteLocation location;

            public BGSpriteWithAttributes(Sprite sprite, BGSpriteEditor editor, Object parentObject, BGFieldUnitySprite.SpriteLocation location)
            {
                this.sprite = sprite;
                this.editor = editor;
                this.parentObject = parentObject;
                this.location = location;
            }
        }

        private static GUIStyle assetBack;
        private static GUIStyle assetBackDS;

        public static GUIStyle GetBackStyle()
        {
            GUIStyle style;
            switch (BGStyle.GuiSkin)
            {
                case BGGuiSkin.Light:
                    style = assetBack;
                    break;
                case BGGuiSkin.Dark:
                    style = assetBackDS;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (style != null && style.normal.background != null) return style;

            style = new GUIStyle(BGStyle.Underscore);
            Color color;
            switch (BGStyle.GuiSkin)
            {
                case BGGuiSkin.Light:
                    color = BGEditorPrefs.AssetBackColor;
                    assetBack = style;
                    break;
                case BGGuiSkin.Dark:
                    color = BGEditorPrefs.AssetBackColorDS;
                    assetBackDS = style;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            var oldTexture = style.normal.background;
            var newTexture = new Texture2D(oldTexture.width, oldTexture.height, TextureFormat.RGBA32, false);
            Object.DontDestroyOnLoad(newTexture);
            newTexture.hideFlags = HideFlags.DontUnloadUnusedAsset;


            var oldColors = oldTexture.GetPixels();
            var colors = new Color[oldColors.Length];
            Array.Copy(oldColors, colors, oldColors.Length);
            for (var i = 0; i < colors.Length; i++)
            {
                var col = colors[i];
                if (col != Color.white) continue;
                colors[i] = color;
            }

            newTexture.SetPixels(colors);
            newTexture.Apply();
            style.normal.background = newTexture;
            return style;
        }

        public static void ResetAssetBackgound()
        {
            assetBack = assetBackDS = null;
        }
    }
}