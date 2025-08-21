/*
<copyright file="BGCalcVarEditorColor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorColor: BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeColor.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            GUILayout.Label("", BGStyle.Cell, ctx.Options);
            var rect = GUILayoutUtility.GetLastRect();
            var position = new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4);
            variable.Value = EditorGUI.ColorField(position, (Color)variable.Value);

            // variable.Value = EditorGUILayout.ColorField("", (Color)variable.Value, BGStyle.Cell, ctx.Options);
        }
    }
}