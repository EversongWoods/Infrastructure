/*
<copyright file="BGFieldManagerUnitySpriteMultiple.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerUnitySpriteMultiple : BGFieldManagerUnityAssetArrayA<Sprite>
    {
        public override string SupportedFileFormats => "psd,tiff,jpg,tga,png,gif,bmp,iff,pict";

        protected override bool CanBeResolved(Object o)
        {
            if (!(o is Texture2D texture)) return false;
            var path = AssetDatabase.GetAssetPath(texture);
            if (path == null) return false;
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) return false;
            if (importer.textureType != TextureImporterType.Sprite) return false;
            return true;
        }

        protected override void ShowValue(Rect rect, Sprite value)
        {
            if (value == null) return;
            GUI.DrawTexture(rect, value.texture);
        }
    }
}