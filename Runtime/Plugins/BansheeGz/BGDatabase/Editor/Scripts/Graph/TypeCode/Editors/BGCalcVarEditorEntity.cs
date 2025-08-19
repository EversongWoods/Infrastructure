/*
<copyright file="BGCalcVarEditorEntity.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorEntity : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeEntity.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            var entity = (BGEntity)variable.Value;
            var message = entity == null ? "[None]" : entity.FullName;
            if (!GUILayout.Button(message, BGStyle.CellButton, ctx.Options)) return;

            BGMetaManagerA.SelectEntity(e => variable.Value = e);
        }
    }
}