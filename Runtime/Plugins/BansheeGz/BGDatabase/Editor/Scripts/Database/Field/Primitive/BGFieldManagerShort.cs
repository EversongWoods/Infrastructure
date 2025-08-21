/*
<copyright file="BGFieldManagerShort.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerShort : BGFieldManagerInlinedA<short>
    {
        protected override short ShowEditor(short value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static short Show(short value, BGFieldViewContext fieldContext)
        {
            var newValue = EditorGUILayout.IntField(value, GetStyle(fieldContext), fieldContext.Options);
            if (newValue < short.MinValue || newValue > short.MaxValue) return value;
            return (short)newValue;
        }
    }
}