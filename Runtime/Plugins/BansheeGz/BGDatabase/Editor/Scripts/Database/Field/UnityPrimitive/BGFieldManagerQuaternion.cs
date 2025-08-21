/*
<copyright file="BGFieldManagerQuaternion.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerQuaternion : BGFieldManagerInlinedA<Quaternion>
    {
        protected override Quaternion ShowEditor(Quaternion value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static Quaternion Show(Quaternion value, BGFieldViewContext fieldContext)
        {
            var newValue = Quaternion.identity;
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