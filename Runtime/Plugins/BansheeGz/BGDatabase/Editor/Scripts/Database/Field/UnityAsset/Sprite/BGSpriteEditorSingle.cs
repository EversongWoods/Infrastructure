/*
<copyright file="BGSpriteEditorSingle.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSpriteEditorSingle : BGSpriteEditor
    {
        private static readonly BGFieldManagerUnityAssetA<Sprite>.CacheForAsset cache = new BGFieldManagerUnityAssetA<Sprite>.CacheForAsset();

        public override void OnFileChosen(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> field, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath)
        {
            OnDrag(context, field, entity, loaderManager, obj, assetPath);
        }

        public override void OnDrag(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> field, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath)
        {
            field.SetStoredValue(entity.Index, assetPath);
            CheckIfAvailable(loaderManager, field.AssetLoader, assetPath);
        }

        public override BGSpriteWithAttributes Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, BGFieldUnitySprite.SpriteLocation location)
        {
            Sprite sprite = null;
            if (location.Location == BGFieldUnitySprite.LocationEnum.Single && !string.IsNullOrEmpty(location.AssetPath))
                if (!cache.Get(location.FullPath, loader, out sprite))
                {
                    sprite = loaderManager.TryToLoad<Sprite>(location.AssetPath, loader);
                    cache.Add(loader, location.FullPath, sprite);
                }

            return new BGSpriteWithAttributes(
                sprite,
                this,
                null,
                location
            );
        }
    }
}