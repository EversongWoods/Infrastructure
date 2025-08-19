/*
<copyright file="BGFieldManagerLong.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerLong : BGFieldManagerInlinedA<long>
    {
        protected override long ShowEditor(long value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static long Show(long value, BGFieldViewContext fieldContext)
        {
            return EditorGUILayout.LongField(value, GetStyle(fieldContext), fieldContext.Options);
        }
    }
}