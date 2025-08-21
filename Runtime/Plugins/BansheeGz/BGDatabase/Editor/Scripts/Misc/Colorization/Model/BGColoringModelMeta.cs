/*
<copyright file="BGColoringModelMeta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public class BGColoringModelMeta : BGColoringWithId
    {
        public enum BGColoringModeEnum
        {
            NoColor,
            SolidColor
        }
        
        public string MetaId;
        public BGColoringModeEnum Mode;
        public Color Color;
        public string Id => MetaId;
    }
}