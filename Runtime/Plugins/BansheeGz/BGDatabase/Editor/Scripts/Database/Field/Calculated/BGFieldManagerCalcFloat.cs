/*
<copyright file="BGFieldManagerCalcFloat.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcFloat : BGFieldManagerCalcA<float>
    {
        // public override BGCalcTypeCode TypeCode => BGCalcTypeCodeRegistry.Float;
        protected override void ShowValue(float value) => EditorGUILayout.FloatField(value, BGStyle.Editor_textField);
    }
}