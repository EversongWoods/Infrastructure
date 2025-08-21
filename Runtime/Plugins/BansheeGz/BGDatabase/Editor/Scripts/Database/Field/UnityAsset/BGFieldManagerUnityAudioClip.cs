/*
<copyright file="BGFieldManagerUnityAudioClip.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerUnityAudioClip : BGFieldManagerUnityAssetA<AudioClip>
    {
        public override string SupportedFileFormats => "mp3,ogg,wav,aiff,aif,mod,it,s3m,xm";
    }
}