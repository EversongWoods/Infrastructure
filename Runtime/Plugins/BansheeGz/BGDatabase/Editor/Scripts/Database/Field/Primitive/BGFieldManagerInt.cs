/*
<copyright file="BGFieldManagerInt.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerInt : BGFieldManagerInlinedA<int>
    {
        protected override int ShowEditor(int value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static int Show(int value, BGFieldViewContext fieldContext)
        {
            return EditorGUILayout.IntField(value, GetStyle(fieldContext), fieldContext.Options);
        }
    }
}