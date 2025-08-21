/*
<copyright file="BGFieldManagerCalcList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcList : BGFieldManagerCalcA<IList>
    {
        protected override string GetValueText(BGFieldCalcA<IList> field, IList calculatedValue)
        {
            if (calculatedValue == null || calculatedValue.Count == 0) return "[None]";
            var result = "";
            foreach (var item in calculatedValue)
            {
                if (result.Length != 0) result += "|";
                if (item == null) result += "[null]";
                else result += item.ToString();
            }
            return result;
        }

        protected override void ShowValue(IList value) => EditorGUILayout.TextField(GetValueText(null, value), BGStyle.Editor_textField);
    }
}