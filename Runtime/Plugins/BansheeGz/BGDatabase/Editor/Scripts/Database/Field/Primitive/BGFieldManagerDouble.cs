/*
<copyright file="BGFieldManagerDouble.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerDouble : BGFieldManagerInlinedA<double>
    {
        protected override double ShowEditor(double value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static double Show(double value, BGFieldViewContext fieldContext)
        {
            return EditorGUILayout.DoubleField(value, GetStyle(fieldContext), fieldContext.Options);
        }
    }
}