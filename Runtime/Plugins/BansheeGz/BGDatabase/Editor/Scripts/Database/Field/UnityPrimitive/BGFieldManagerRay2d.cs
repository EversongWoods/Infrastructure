/*
<copyright file="BGFieldManagerRay2d.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerRay2d : BGFieldManagerWithButtonA
    {
        protected override Vector2 PopupSize => new Vector2(300, 100);

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (field.CustomStringFormatSupported) return BGUtil.ToString(field, entity.Index);

            var fieldTyped = (BGFieldRay2d)field;
            var value = fieldTyped[entity.Index];
            var origin = value.origin;
            var direction = value.direction;
            return BGUtil.Format("[$,$][$,$]", origin.x, origin.y, direction.x, direction.y);
        }

        protected override void PopupGui(BGEntity entity, BGField field)
        {
            var fieldTyped = (BGFieldRay2d)field;
            var value = fieldTyped[entity.Index];
            var origin = value.origin;
            var direction = value.direction;
            var newOrigin = EditorGUILayout.Vector2Field("Origin", origin);
            var newDirection = EditorGUILayout.Vector2Field("Direction", direction);
            if (origin != newOrigin || direction != newDirection)
            {
                entityContext.SetLastUpdatedFieldId(field.Id);
                fieldTyped[entity.Index] = new Ray2D(newOrigin, newDirection);
            }
        }
    }
}