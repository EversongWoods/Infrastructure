/*
<copyright file="BGCalcVarEditorSByte.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorSByte : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeSByte.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = (sbyte)EditorGUILayout.IntField((sbyte)variable.Value, BGStyle.Cell, ctx.Options);
        }
    }
}