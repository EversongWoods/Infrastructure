/*
<copyright file="BGRuntimeFieldManagerFloatNullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldFloatNullableContract))]
    public class BGRuntimeFieldManagerFloatNullable : BGRuntimeFieldManagerNullable<float>
    {
        protected override void EditValue(BGFieldCellContext context, GUILayoutOption[] options)
        {
            if (GUILayout.Button("" + GetValue(context), BGRuntimeStyle.CellButtonLB, options)) BGRuntimeFieldManagerFloat.Popup(context, context.CreatePointer());
        }
    }
}