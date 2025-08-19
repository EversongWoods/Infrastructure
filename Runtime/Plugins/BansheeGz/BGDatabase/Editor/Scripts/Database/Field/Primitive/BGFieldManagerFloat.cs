/*
<copyright file="BGFieldManagerFloat.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerFloat : BGFieldManagerInlinedA<float>
    {
        protected override float ShowEditor(float value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static float Show(float value, BGFieldViewContext fieldContext)
        {
            return EditorGUILayout.FloatField(value, GetStyle(fieldContext), fieldContext.Options);
        }
    }
}