/*
<copyright file="BGCalcVarEditorId.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorId : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeBGId.Code;

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            var value = ((BGId)variable.Value).ToString();
            var newId = EditorGUILayout.TextField(value, BGStyle.Cell, ctx.Options);
            if (value == newId) return;

            if (BGId.TryParse(value, out var id)) variable.Value = id;
        }
    }
}