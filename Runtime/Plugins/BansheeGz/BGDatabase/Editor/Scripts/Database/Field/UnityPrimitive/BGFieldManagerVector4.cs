/*
<copyright file="BGFieldManagerVector4.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerVector4 : BGFieldManagerInlinedA<Vector4>
    {
        protected override Vector4 ShowEditor(Vector4 value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static Vector4 Show(Vector4 value, BGFieldViewContext fieldContext)
        {
            var newValue = Vector4.zero;
            var controlWidth = fieldContext.Width / 4;


            var options = BGEditorUtility.GetOptions(controlWidth, fieldContext.Height);
            newValue.x = EditorGUILayout.FloatField(value.x, BGStyle.CellLB, options);
            newValue.y = EditorGUILayout.FloatField(value.y, BGStyle.CellLB, options);
            newValue.z = EditorGUILayout.FloatField(value.z, BGStyle.CellLB, options);
            newValue.w = EditorGUILayout.FloatField(value.w, GetStyle(fieldContext), options);

            return newValue;
        }
    }
}