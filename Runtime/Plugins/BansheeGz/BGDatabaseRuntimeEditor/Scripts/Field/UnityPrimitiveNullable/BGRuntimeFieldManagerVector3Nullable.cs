/*
<copyright file="BGRuntimeFieldManagerVector3Nullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldVector3NullableContract))]
    public class BGRuntimeFieldManagerVector3Nullable : BGRuntimeFieldManagerNullable<Vector3>
    {
        protected override void EditValue(BGFieldCellContext context, GUILayoutOption[] options)
        {
            if (GUILayout.Button("" + ((Vector3?)GetValue(context)).Value, BGRuntimeStyle.CellButtonLB, options)) BGRuntimeFieldManagerVector3.Popup(context, context.CreatePointer());
        }
    }
}