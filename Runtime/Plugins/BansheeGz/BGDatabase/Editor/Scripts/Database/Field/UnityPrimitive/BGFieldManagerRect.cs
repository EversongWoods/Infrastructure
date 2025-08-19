/*
<copyright file="BGFieldManagerRect.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerRect : BGFieldManagerWithButtonA
    {
        protected override Vector2 PopupSize => new Vector2(300, 100);

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (field.CustomStringFormatSupported) return BGUtil.ToString(field, entity.Index);

            var fieldTyped = (BGFieldRect)field;
            var value = fieldTyped[entity.Index];
            return BGUtil.Format("[$,$][$,$]", value.x, value.y, value.width, value.height);
        }

        protected override void PopupGui(BGEntity entity, BGField field)
        {
            var fieldTyped = (BGFieldRect)field;
            var value = fieldTyped[entity.Index];
            var newValue = EditorGUILayout.RectField("Rect", value);
            if (value != newValue)
            {
                entityContext.SetLastUpdatedFieldId(field.Id);
                fieldTyped[entity.Index] = newValue;
            }
        }
    }
}