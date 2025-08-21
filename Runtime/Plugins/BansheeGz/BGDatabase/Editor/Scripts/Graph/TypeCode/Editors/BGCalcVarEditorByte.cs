/*
<copyright file="BGCalcVarEditorByte.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorByte : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeByte.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = (byte)EditorGUILayout.IntField((byte)variable.Value, BGStyle.Cell, ctx.Options);
        }
    }
}