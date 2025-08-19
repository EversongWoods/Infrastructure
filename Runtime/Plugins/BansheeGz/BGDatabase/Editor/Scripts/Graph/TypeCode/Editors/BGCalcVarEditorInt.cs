/*
<copyright file="BGCalcVarEditorInt.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorInt : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeInt.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = EditorGUILayout.IntField((int)variable.Value, BGStyle.Cell, ctx.Options);
        }
    }
}