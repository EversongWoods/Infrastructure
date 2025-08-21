/*
<copyright file="BGFieldManagerColor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerColor : BGFieldManagerA
    {
        public override bool CanReceiveKeyboardFocus => false;
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var typed = (BGFieldColorContract)field;
            var value = typed[entity.Index];

            ShowEditor(fieldContext, value, color =>
            {
                typed[entity.Index] = color;
                context.SetLastUpdatedFieldId(field.Id);
            });
        }

        public static void ShowEditor(BGFieldViewContext fieldContext, Color value, Action<Color> setter)
        {
            GUILayout.Label("", fieldContext.Last ? BGStyle.Cell : BGStyle.CellLB, fieldContext.Options);
            var rect = GUILayoutUtility.GetLastRect();
            var position = new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4);

            EditorGUI.BeginChangeCheck();
            var newValue = EditorGUI.ColorField(position, value);
            if (EditorGUI.EndChangeCheck()) setter(newValue);
        }
    }
}