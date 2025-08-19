/*
<copyright file="BGCalcVarEditorBool.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorBool : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeBool.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = GUILayout.Toggle((bool)variable.Value, "", BGStyle.CellToggle, ctx.Options);
        }
    }
}