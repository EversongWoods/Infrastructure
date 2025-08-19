/*
<copyright file="BGCalcVarEditorFloat.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorFloat : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeFloat.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = EditorGUILayout.FloatField((float)variable.Value, BGStyle.Cell, ctx.Options);
        }
    }
}