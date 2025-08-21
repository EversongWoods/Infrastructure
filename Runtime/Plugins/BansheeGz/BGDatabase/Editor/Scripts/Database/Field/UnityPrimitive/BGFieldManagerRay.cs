/*
<copyright file="BGFieldManagerRay.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerRay : BGFieldManagerWithButtonA
    {
        protected override Vector2 PopupSize => new Vector2(300, 100);

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (field.CustomStringFormatSupported) return BGUtil.ToString(field, entity.Index);

            var fieldTyped = (BGFieldRay)field;
            var value = fieldTyped[entity.Index];
            var origin = value.origin;
            var direction = value.direction;
            return BGUtil.Format("[$,$,$][$,$,$]", origin.x, origin.y, origin.z, direction.x, direction.y, direction.z);
        }

        protected override void PopupGui(BGEntity entity, BGField field)
        {
            var fieldTyped = (BGFieldRay)field;
            var value = fieldTyped[entity.Index];
            var origin = value.origin;
            var direction = value.direction;
            var newOrigin = EditorGUILayout.Vector3Field("Origin", origin);
            var newDirection = EditorGUILayout.Vector3Field("Direction", direction);
            if (origin != newOrigin || direction != newDirection)
            {
                entityContext.SetLastUpdatedFieldId(field.Id);
                fieldTyped[entity.Index] = new Ray(newOrigin, newDirection);
            }
        }
    }
}