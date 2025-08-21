/*
<copyright file="BGFieldManagerUnityTexture.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerUnityTexture : BGFieldManagerUnityAssetA<Texture>
    {
        public override string SupportedFileFormats => "psd,tiff,jpg,tga,png,gif,bmp,iff,pict";

        protected override void ShowValue(Rect rect, Texture value)
        {
            GUI.DrawTexture(rect, value);
        }
    }
}