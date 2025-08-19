/*
<copyright file="BGFieldManagerUnityFont.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerUnityFont : BGFieldManagerUnityAssetA<Font>
    {
        public override string SupportedFileFormats => "ttf,dfont,otf";

        protected override void ShowValue(Rect rect, Font value)
        {
            GUI.DrawTexture(rect, AssetPreview.GetMiniThumbnail(value));
        }
    }
}