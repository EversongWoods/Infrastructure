/*
<copyright file="BGColoringModelField.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public class BGColoringModelField : BGColoringModelCell, BGColoringWithId , ISerializationCallbackReceiver
    {
        public enum BGColoringModeEnum
        {
            NoColor,
            SolidColor,
            EnumValueBased,
            SingleRelationBased,
            Code,
            Graph,
        }

        //serialization
        public BGColoringModeEnum Mode;
        public string FieldId;        
        public Color Color;

        //props
        protected override bool IsEnumMode => Mode == BGColoringModeEnum.EnumValueBased;
        protected override bool IsRelationMode => Mode == BGColoringModeEnum.SingleRelationBased;
        public string Id => FieldId;
        

    }

}