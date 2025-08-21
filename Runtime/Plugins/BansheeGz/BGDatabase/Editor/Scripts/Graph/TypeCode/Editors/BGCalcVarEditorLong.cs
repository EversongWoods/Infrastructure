/*
<copyright file="BGCalcVarEditorLong.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorLong : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeLong.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = EditorGUILayout.LongField((long)variable.Value, BGStyle.Cell, ctx.Options);
        }
    }
}