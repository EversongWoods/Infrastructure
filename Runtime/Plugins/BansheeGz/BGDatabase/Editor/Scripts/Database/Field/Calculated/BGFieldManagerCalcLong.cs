/*
<copyright file="BGFieldManagerCalcLong.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcLong : BGFieldManagerCalcA<long>
    {
        // public override BGCalcTypeCode TypeCode => BGCalcTypeCodeRegistry.Long;
        protected override void ShowValue(long value) => EditorGUILayout.LongField(value, BGStyle.Editor_textField);
    }
}