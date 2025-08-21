/*
<copyright file="BGSpriteEditorNoProtocol.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGSpriteEditorNoProtocol : BGSpriteEditor
    {
        public override void OnDrag(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> field, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath)
        {
            throw new NotImplementedException();
        }

        public override BGSpriteWithAttributes Load(BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, BGFieldUnitySprite.SpriteLocation location)
        {
            throw new NotImplementedException();
        }

        public override void OnFileChosen(BGEntityViewContext context, BGFieldUnityAssetA<Sprite> field, BGEntity entity, BGAssetLoaderManagerA loaderManager, Object obj, string assetPath)
        {
            throw new NotImplementedException();
        }
    }
}