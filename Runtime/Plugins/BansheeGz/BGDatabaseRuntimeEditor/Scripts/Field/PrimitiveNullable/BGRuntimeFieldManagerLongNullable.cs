/*
<copyright file="BGRuntimeFieldManagerLongNullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldLongNullable))]
    public class BGRuntimeFieldManagerLongNullable : BGRuntimeFieldManagerNullable<long>
    {
        protected override void EditValue(BGFieldCellContext context, GUILayoutOption[] options)
        {
            if (GUILayout.Button("" + GetValue(context), BGRuntimeStyle.CellButtonLB, options)) BGRuntimeFieldManagerLong.Popup(context, context.CreatePointer());
        }
    }
}