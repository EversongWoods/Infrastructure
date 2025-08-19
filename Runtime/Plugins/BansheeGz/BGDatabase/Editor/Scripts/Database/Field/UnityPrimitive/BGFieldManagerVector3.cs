/*
<copyright file="BGFieldManagerVector3.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerVector3 : BGFieldManagerInlinedA<Vector3>
    {
        protected override Vector3 ShowEditor(Vector3 value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static Vector3 Show(Vector3 value, BGFieldViewContext fieldContext)
        {
            var newValue = Vector3.zero;
            var controlWidth = fieldContext.Width / 3;

            var options = BGEditorUtility.GetOptions(controlWidth, fieldContext.Height);

            newValue.x = EditorGUILayout.FloatField(value.x, BGStyle.CellLB, options);
            newValue.y = EditorGUILayout.FloatField(value.y, BGStyle.CellLB, options);
            newValue.z = EditorGUILayout.FloatField(value.z, GetStyle(fieldContext), options);
            return newValue;
        }
    }
}