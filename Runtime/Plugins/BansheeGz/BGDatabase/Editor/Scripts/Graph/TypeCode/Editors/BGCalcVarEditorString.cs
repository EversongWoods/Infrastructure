/*
<copyright file="BGCalcVarEditorString.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorString : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeString.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = EditorGUILayout.TextField((string)variable.Value, BGStyle.Cell, ctx.Options);
        }
    }
}