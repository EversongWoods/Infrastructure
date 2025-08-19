/*
<copyright file="BGSpriteEditorMultiple.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSpriteEditorMultiple : BGSpriteEditorComplexA
    {
        private static readonly SpritesCache cache = new SpritesCache();

        public override void OnDrag(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> assetField, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath)
        {
            if (obj is Texture2D) ChoseSpriteByParent(obj, null, context, assetField, entity, loaderManager, assetPath, null);
            else
            {
                var sprite = obj as Sprite;
                var spriteLocation = new BGFieldUnitySprite.SpriteLocation(BGFieldUnitySprite.LocationEnum.Multiple, assetPath, GetSpriteName(sprite));

                var fullPath = spriteLocation.FullPath;
                assetField.SetStoredValue(entity.Index, fullPath);
                CheckIfAvailable(loaderManager, assetField.AssetLoader, fullPath);
            }
        }

        public override void OnFileChosen(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> assetField, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath)
        {
            var texture2D = obj as Texture2D;
            BGEditorUtility.ExitIf(texture2D == null, "Texture2D is null");

            ChoseSpriteByParent(obj, null, context, assetField, entity, loaderManager, assetPath, null);
        }

        public override BGSpriteWithAttributes Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, BGFieldUnitySprite.SpriteLocation location)
        {
            Sprite sprite = null;
            Texture2D texture2D = null;
            if (location.Location == BGFieldUnitySprite.LocationEnum.Multiple && !string.IsNullOrEmpty(location.AssetPath) && !string.IsNullOrEmpty(location.SubAssetPath))
            {
                if (!cache.Get(location.FullPath, loader, out var data))
                {
                    texture2D = loaderManager.TryToLoad<Texture2D>(location.AssetPath, loader);
                    var sprites = loaderManager.TryToLoadAll<Sprite>(location.AssetPath, loader);
                    if (sprites != null && sprites.Length > 0)
                        foreach (var s in sprites)
                        {
                            if (s.name != location.SubAssetPath) continue;
                            sprite = s;
                            break;
                        }

                    cache.Add(loader, location.FullPath, texture2D, sprite);
                }
                else
                {
                    sprite = data.sprite;
                    texture2D = data.parent as Texture2D;
                }
            }

            return new BGSpriteWithAttributes(
                sprite, this, texture2D, location
            );
        }

        protected override Sprite[] SpritesGetter(Object parent)
        {
            var path = AssetDatabase.GetAssetPath(parent);
            var assetsAtPath = AssetDatabase.LoadAllAssetsAtPath(path);
            return assetsAtPath.OfType<Sprite>().ToArray();
        }

        protected override void SpriteSetter(Sprite sprite, string texturePath, BGFieldUnityAssetA<Sprite> assetField, BGEntity entity, BGEntityViewContext context,
            BGAssetLoaderManagerA loaderManager)
        {
            var spriteLocation = new BGFieldUnitySprite.SpriteLocation(BGFieldUnitySprite.LocationEnum.Multiple, texturePath, GetSpriteName(sprite));
            var fullPath = spriteLocation.FullPath;
            assetField.SetStoredValue(entity.Index, fullPath);

            context.SetLastUpdatedFieldId(assetField.Id);
            CheckIfAvailable(loaderManager, assetField.AssetLoader, fullPath);
        }

        /*
        private static Texture2D LoadTexture(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        {
            return loaderManager.TryToLoad<Texture2D>(path, loader);
        }
    */
    }
}