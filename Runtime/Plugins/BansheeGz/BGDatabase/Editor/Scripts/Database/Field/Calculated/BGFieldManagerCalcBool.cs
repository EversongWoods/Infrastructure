/*
<copyright file="BGFieldManagerCalcBool.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcBool : BGFieldManagerCalcA<bool>
    {
        // public override BGCalcTypeCode TypeCode => BGCalcTypeCodeRegistry.Bool;
        protected override void ShowValue(bool value) => EditorGUILayout.Toggle(value, BGStyle.Editor_toggle);
    }
}