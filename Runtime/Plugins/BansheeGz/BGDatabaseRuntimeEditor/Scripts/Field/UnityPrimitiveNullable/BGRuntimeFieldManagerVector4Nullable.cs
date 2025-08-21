/*
<copyright file="BGRuntimeFieldManagerVector4Nullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldVector4NullableContract))]
    public class BGRuntimeFieldManagerVector4Nullable : BGRuntimeFieldManagerNullable<Vector4>
    {
        protected override void EditValue( BGFieldCellContext context, GUILayoutOption[] options)
        {
            if (GUILayout.Button("" + ((Vector4?)GetValue(context)).Value, BGRuntimeStyle.CellButtonLB, options)) BGRuntimeFieldManagerVector4.Popup(context, context.CreatePointer());
        }
    }
}