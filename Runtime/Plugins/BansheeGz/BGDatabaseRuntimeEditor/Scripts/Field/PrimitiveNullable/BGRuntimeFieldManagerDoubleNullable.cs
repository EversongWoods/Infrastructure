/*
<copyright file="BGRuntimeFieldManagerDoubleNullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldDoubleNullableContract))]
    public class BGRuntimeFieldManagerDoubleNullable : BGRuntimeFieldManagerNullable<double>
    {
        protected override void EditValue(BGFieldCellContext context, GUILayoutOption[] options)
        {
            if (GUILayout.Button("" + GetValue(context), BGRuntimeStyle.CellButtonLB, options)) BGRuntimeFieldManagerDouble.Popup(context, context.CreatePointer());
        }
    }
}