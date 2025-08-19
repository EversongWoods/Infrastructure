/*
<copyright file="BGCalcVarEditorVector3.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorVector3 : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeVector3.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = BGFieldManagerVector3.Show((Vector3)variable.Value, ctx);
        }
    }
}