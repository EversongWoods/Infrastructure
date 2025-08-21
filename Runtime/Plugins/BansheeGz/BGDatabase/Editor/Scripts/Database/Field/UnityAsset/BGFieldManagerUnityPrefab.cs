/*
<copyright file="BGFieldManagerUnityPrefab.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerUnityPrefab : BGFieldManagerUnityAssetA<GameObject>
    {
        public override string SupportedFileFormats => "prefab";
    }
}