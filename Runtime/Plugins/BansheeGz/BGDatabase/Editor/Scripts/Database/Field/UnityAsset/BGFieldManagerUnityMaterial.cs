/*
<copyright file="BGFieldManagerUnityMaterial.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerUnityMaterial : BGFieldManagerUnityAssetA<Material>
    {
        public override string SupportedFileFormats => "mat";
    }
}