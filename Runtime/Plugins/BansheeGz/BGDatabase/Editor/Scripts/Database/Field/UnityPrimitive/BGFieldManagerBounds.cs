/*
<copyright file="BGFieldManagerBounds.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerBounds : BGFieldManagerWithButtonA
    {
        protected override Vector2 PopupSize => new Vector2(400, 100);

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (field.CustomStringFormatSupported) return BGUtil.ToString(field, entity.Index);

            var fieldTyped = (BGFieldBounds)field;
            var value = fieldTyped[entity.Index];
            var center = value.center;
            var extends = value.extents;
            return BGUtil.Format("[$,$,$][$,$,$]", center.x, center.y, center.z, extends.x, extends.y, extends.z);
        }

        protected override void PopupGui(BGEntity entity, BGField field)
        {
            var fieldTyped = (BGFieldBounds)field;
            var value = fieldTyped[entity.Index];
            var newValue = EditorGUILayout.BoundsField("Bounds", value);
            if (value != newValue)
            {
                entityContext.SetLastUpdatedFieldId(field.Id);
                fieldTyped[entity.Index] = newValue;
            }
        }
    }
}