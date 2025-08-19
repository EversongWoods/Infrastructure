/*
<copyright file="BGFieldManagerUnityTexture2d.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerUnityTexture2d : BGFieldManagerUnityAssetA<Texture2D>
    {
        public override string SupportedFileFormats => "psd,tiff,jpg,tga,png,gif,bmp,iff,pict";

        protected override void ShowValue(Rect rect, Texture2D value)
        {
            GUI.DrawTexture(rect, value);
        }
    }
}