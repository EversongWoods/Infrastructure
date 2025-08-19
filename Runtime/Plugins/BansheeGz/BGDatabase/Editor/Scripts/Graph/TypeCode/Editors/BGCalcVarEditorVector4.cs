/*
<copyright file="BGCalcVarEditorVector4.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorVector4 : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeVector4.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = BGFieldManagerVector4.Show((Vector4)variable.Value, ctx);
        }
    }
}