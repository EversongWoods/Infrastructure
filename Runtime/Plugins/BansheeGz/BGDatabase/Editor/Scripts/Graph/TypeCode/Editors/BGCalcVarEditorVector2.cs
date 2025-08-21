/*
<copyright file="BGCalcVarEditorVector2.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorVector2 : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeVector2.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = BGFieldManagerVector2.Show((Vector2)variable.Value, ctx);
        }
    }
}