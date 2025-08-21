/*
<copyright file="BGFieldManagerUnitySpriteMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerUnitySpriteMultiple : BGFieldManagerUnityAssetArrayA<Sprite>
    {
        public override string SupportedFileFormats => "psd,tiff,jpg,tga,png,gif,bmp,iff,pict,psb";

        protected override string CanBeResolved(Object o)
        {
            var path = AssetDatabase.GetAssetPath(o);
            if (path == null) return "Asset path can not be resolved using AssetDatabase.GetAssetPath method";
            var importer = AssetImporter.GetAtPath(path);
            if (importer == null) return "Asset importer can not be found using AssetImporter.GetAtPath method";
            if (importer is TextureImporter textureImporter)
            {
                if (textureImporter.textureType != TextureImporterType.Sprite) return "Texture type should be equal to sprite";
                return null;
            }

            if (BGSpriteEditors.IsPsb(importer))
            {
                var settings = BGSpriteEditors.GetPsbSettings(importer);
                if (settings == null) return "Can not load asset settings from PSD importer";
                if (settings.textureType != TextureImporterType.Sprite) return "Texture type should be equal to sprite";
                return null;
            }

            return $"The asset of type {o.GetType().FullName} is not supported";
        }

        protected override void ShowValue(Rect rect, Sprite value)
        {
            if (value == null) return;
            GUI.DrawTexture(rect, value.texture);
        }
    }
}