/*
<copyright file="BGFieldManagerCalcString.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcString : BGFieldManagerCalcA<string>
    {
        // public override BGCalcTypeCode TypeCode => BGCalcTypeCodeRegistry.String;
        protected override void ShowValue(string value)
        {
            if (value == null) EditorGUILayout.TextField("[None]", BGStyle.Editor_textField);
            else
            {
                BGEditorUtility.Horizontal(() =>
                {
                    EditorGUILayout.TextField(value, BGStyle.Editor_textField);
                    if (BGEditorUtility.Button("Copy", 50)) BGEditorUtility.CopyToClipboard(value);
                });
            }
        }
    }
}