/*
<copyright file="BGCalcVarEditorShort.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorShort : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeShort.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = (short)EditorGUILayout.IntField((short)variable.Value, BGStyle.Cell, ctx.Options);
        }
    }
}