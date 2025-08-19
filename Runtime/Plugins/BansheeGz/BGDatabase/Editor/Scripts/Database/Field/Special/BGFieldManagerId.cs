/*
<copyright file="BGFieldManagerId.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerId : BGFieldManagerInlinedA<BGId>
    {
        protected override BGId ShowEditor(BGId value, BGFieldViewContext fieldContext)
        {
            return Show(value, fieldContext);
        }

        public static BGId Show(BGId value, BGFieldViewContext fieldContext)
        {
            var oldValue = value.ToString();
            var result = EditorGUILayout.TextField(oldValue, GetStyle(fieldContext), fieldContext.Options);
            try
            {
                if (result != oldValue) value = new BGId(result);
            }
            catch
            {
                // ignored
            }

            return value;
        }
    }
}