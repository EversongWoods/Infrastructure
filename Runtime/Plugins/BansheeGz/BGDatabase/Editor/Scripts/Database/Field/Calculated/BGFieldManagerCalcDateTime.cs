/*
<copyright file="BGFieldManagerCalcDateTime.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcDateTime : BGFieldManagerCalcA<DateTime>
    {
        protected override void BeforeSettings(BGFieldCalcA<DateTime> field)
        {
            var typed = (BGFieldCalcDateTime)field;
            BGEditorUtility.TextField(
                new GUIContent("Custom format",
                    "Custom format for datetime value (for example yyyy/MM/dd HH:mm:ss fff). " +
                    "Currently affects the way a value is shown in database GUI only." +
                    "Search for 'C# Custom date and time format strings' for more information"), typed.CustomFormat, s => typed.CustomFormat = s);
        }

        // public override BGCalcTypeCode TypeCode => BGCalcTypeCodeRegistry.Long;
        protected override void ShowValue(DateTime value)
            => EditorGUILayout.TextField(value.ToString(BGFieldDateTime.DefaultFormat, CultureInfo.InvariantCulture), BGStyle.Editor_textField);

        protected override string GetValueText(BGFieldCalcA<DateTime> field, DateTime calculatedValue)
        {
            var typed = (BGFieldCalcDateTime) field;
            if (!string.IsNullOrEmpty(typed.CustomFormat))
            {
                try
                {
                    return calculatedValue.ToString(typed.CustomFormat, CultureInfo.InvariantCulture);
                }
                catch
                {
                    //ignore
                }
            }
            return BGFieldDateTime.ValueToString(calculatedValue);
        }
    }
}