/*
<copyright file="BGRuntimeFieldManagerIntNullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldIntNullableContract))]
    public class BGRuntimeFieldManagerIntNullable : BGRuntimeFieldManagerNullable<int>
    {
        protected override void EditValue(BGFieldCellContext context, GUILayoutOption[] options)
        {
            if (GUILayout.Button("" + GetValue(context), BGRuntimeStyle.CellButtonLB, options)) BGRuntimeFieldManagerInt.Popup(context, context.CreatePointer());
        }
    }
}