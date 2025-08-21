/*
<copyright file="BGFieldManagerCodedObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCodedObject : BGFieldManagerCodedA<object>
    {
        protected override void NewField(BGMetaEntity meta, string name, Type delegateType)
        {
            new BGFieldCodedObject(meta, name, delegateType);
        }

        protected override void OnConfigEdit(BGFieldCodedA<object> typed)
        {
            var typedField = (BGFieldCodedObject)typed;
            BGEditorUtility.TextField(new GUIContent("Type constraint", "If you set type constraint- code generator will change the type of the field from object to this type"),
                typedField.ObjectType, v => typedField.ObjectType = v);
        }
    }
}