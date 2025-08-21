/*
<copyright file="BGRuntimeFieldManagerBoolNullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldBoolNullableContract))]
    public class BGRuntimeFieldManagerBoolNullable : BGRuntimeFieldManagerNullable<bool>
    {
        protected override void EditValue(BGFieldCellContext context, GUILayoutOption[] options) => context.field.SetValue(context.entity.Index, GUILayout.Toggle((bool)context.field.GetValue(context.entity.Index), "", BGRuntimeStyle.CellToggleLB, options));
    }
}