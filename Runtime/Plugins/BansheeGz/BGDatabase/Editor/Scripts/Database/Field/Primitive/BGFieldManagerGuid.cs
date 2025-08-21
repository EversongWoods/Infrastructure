/*
<copyright file="BGFieldManagerGuid.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerGuid : BGFieldManagerInlinedA<Guid>
    {
        protected override Guid ShowEditor(Guid value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static Guid Show(Guid value, BGFieldViewContext fieldContext)
        {
            var oldValue = value.ToString();
            var result = EditorGUILayout.TextField(oldValue, GetStyle(fieldContext), fieldContext.Options);
            try
            {
                if (result != oldValue) value = new Guid(result);
            }
            catch
            {
                // ignored
            }

            return value;
        }
    }
}