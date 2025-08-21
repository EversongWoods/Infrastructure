/*
<copyright file="BGFieldManagerByte.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerByte : BGFieldManagerInlinedA<byte>
    {
        protected override byte ShowEditor(byte value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static byte Show(byte value, BGFieldViewContext fieldContext)
        {
            var newValue = EditorGUILayout.IntField(value, GetStyle(fieldContext), fieldContext.Options);
            if (newValue < byte.MinValue || newValue > byte.MaxValue) return value;
            return (byte)newValue;
        }
    }
}