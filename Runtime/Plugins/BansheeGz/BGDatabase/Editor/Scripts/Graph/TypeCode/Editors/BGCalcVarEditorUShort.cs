/*
<copyright file="BGCalcVarEditorUShort.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorUShort : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeUShort.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = (ushort)EditorGUILayout.IntField((ushort)variable.Value, BGStyle.Cell, ctx.Options);
        }
    }
}