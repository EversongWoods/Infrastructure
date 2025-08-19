/*
<copyright file="BGFieldManagerVector2.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerVector2 : BGFieldManagerInlinedA<Vector2>
    {
        protected override Vector2 ShowEditor(Vector2 value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static Vector2 Show(Vector2 value, BGFieldViewContext fieldContext)
        {
            var newValue = Vector2.zero;
            var controlWidth = fieldContext.Width / 2;

            var options = BGEditorUtility.GetOptions(controlWidth, fieldContext.Height);

            newValue.x = EditorGUILayout.FloatField(value.x, BGStyle.CellLB, options);
            newValue.y = EditorGUILayout.FloatField(value.y, GetStyle(fieldContext), options);
            return newValue;
        }
    }
}