/*
<copyright file="BGFieldManagerDecimal.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerDecimal : BGFieldManagerInlinedA<decimal>
    {
        protected override decimal ShowEditor(decimal value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static decimal Show(decimal value, BGFieldViewContext fieldContext)
        {
            EditorGUI.BeginChangeCheck();
            var result = EditorGUILayout.TextField("" + value, GetStyle(fieldContext), fieldContext.Options);
            var changed = EditorGUI.EndChangeCheck();
            if (!changed) return value;
            return !decimal.TryParse(result, out var newValue) ? value : newValue;
        }
    }
}