/*
<copyright file="BGCalcVarEditorEntitySource.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorEntitySource : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeSource.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            variable.Value = EditorGUILayout.EnumPopup((BGCalcUnitSourceEnum)variable.Value, BGStyle.CellPopup, ctx.Options);
        }
    }
}