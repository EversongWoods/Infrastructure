/*
<copyright file="BGColoringModelEntity.cs" company="Origine">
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
    public class BGColoringModelEntity : BGColoringModelCell, BGColoringWithId
    {
        public enum BGColoringModeEnum
        {
            NoColor,
            EnumValueBased,
            SingleRelationBased,
            Code,
            Graph,
        }

        //serialized
        public string MetaId;
        public BGColoringModeEnum Mode;

        //props
        protected override bool IsEnumMode => Mode == BGColoringModeEnum.EnumValueBased;
        protected override bool IsRelationMode => Mode == BGColoringModeEnum.SingleRelationBased;

        public string Id => MetaId;
    }
}