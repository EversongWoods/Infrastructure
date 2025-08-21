/*
<copyright file="BGSpriteEditorMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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
            if (!(obj is Sprite sprite)) ChoseSpriteByParent(obj, null, context, assetField, entity, loaderManager, assetPath, null);
            else
            {
                var spriteLocation = new BGFieldUnitySprite.SpriteLocation(BGFieldUnitySprite.LocationEnum.Multiple, assetPath, GetSpriteName(sprite));

                var fullPath = spriteLocation.FullPath;
                assetField.SetStoredValue(entity.Index, fullPath);
                CheckIfAvailable(loaderManager, assetField.AssetLoader, fullPath);
            }
        }

        public override void OnFileChosen(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> assetField, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath)
        {
            // var texture2D = obj as Texture2D;
            BGEditorUtility.ExitIf(obj == null, "Asset is null");

            ChoseSpriteByParent(obj, null, context, assetField, entity, loaderManager, assetPath, null);
        }

        public override BGSpriteWithAttributes Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, BGFieldUnitySprite.SpriteLocation location)
        {
            Sprite sprite = null;
            Object parent = null;
            if (location.Location == BGFieldUnitySprite.LocationEnum.Multiple && !string.IsNullOrEmpty(location.AssetPath) && !string.IsNullOrEmpty(location.SubAssetPath))
            {
                if (!cache.Get(location.FullPath, loader, out var data))
                {
                    parent = loaderManager.TryToLoad<Object>(location.AssetPath, loader);
                    var sprites = loaderManager.TryToLoadAll<Sprite>(location.AssetPath, loader);
                    if (sprites != null && sprites.Length > 0)
                        foreach (var s in sprites)
                        {
                            if (s.name != location.SubAssetPath) continue;
                            sprite = s;
                            break;
                        }

                    cache.Add(loader, location.FullPath, parent, sprite);
                }
                else
                {
                    sprite = data.sprite;
                    parent = data.parent;
                }
            }

            return new BGSpriteWithAttributes(
                sprite, this, parent, location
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