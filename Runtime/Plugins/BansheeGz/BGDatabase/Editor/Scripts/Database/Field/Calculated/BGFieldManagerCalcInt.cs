/*
<copyright file="BGFieldManagerCalcInt.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcInt : BGFieldManagerCalcA<int>
    {
        // public override BGCalcTypeCode TypeCode => BGCalcTypeCodeRegistry.Int;
        protected override void ShowValue(int value) => EditorGUILayout.IntField(value, BGStyle.Editor_textField);
    }
}