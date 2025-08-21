/*
<copyright file="BGRuntimeFieldManagerBool.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldBoolContract))]
    public class BGRuntimeFieldManagerBool : BGRuntimeFieldManager
    {
        public override void Edit(BGFieldCellContext context)
        {
            context.styles[0] = context.last ? BGRuntimeStyle.CellToggle : BGRuntimeStyle.CellToggleLB;
            if (!BGRuntimeEntitiesTableCustomProcessor.PreProcess(context))
            {
                var field = (BGFieldBoolContract) context.field;
                var value = field[context.entity.Index];
                field[context.entity.Index] = GUILayout.Toggle(value, "", context.styles[0], context.options);
                BGRuntimeEntitiesTableCustomProcessor.PostProcess(context);
            }
        }
    }
}