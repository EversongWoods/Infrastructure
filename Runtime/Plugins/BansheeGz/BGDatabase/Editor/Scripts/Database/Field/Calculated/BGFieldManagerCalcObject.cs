/*
<copyright file="BGFieldManagerCalcObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcObject : BGFieldManagerCalcA<object>
    {
        // public override BGCalcTypeCode TypeCode => BGCalcTypeCodeRegistry.Object;

        protected override void ShowValue(object value) => EditorGUILayout.TextField(value==null? "[None]" : value.ToString(), BGStyle.Editor_textField);
    }
}