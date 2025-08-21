/*
<copyright file="BGRuntimeFieldManagerQuaternionNullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldQuaternionNullableContract))]
    public class BGRuntimeFieldManagerQuaternionNullable : BGRuntimeFieldManagerNullable<Quaternion>
    {
        protected override void EditValue(BGFieldCellContext context, GUILayoutOption[] options)
        {
            if (GUILayout.Button("" + GetValue(context), BGRuntimeStyle.CellButtonLB, options)) BGRuntimeFieldManagerQuaternion.Popup(context, context.CreatePointer());
        }
    }
}