/*
<copyright file="BGRuntimeFieldManagerVector2Nullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldVector2NullableContract))]
    public class BGRuntimeFieldManagerVector2Nullable : BGRuntimeFieldManagerNullable<Vector2>
    {
        protected override void EditValue(BGFieldCellContext context, GUILayoutOption[] options)
        {
            if (GUILayout.Button("" + ((Vector2?)GetValue(context)).Value, BGRuntimeStyle.CellButtonLB, options)) BGRuntimeFieldManagerVector2.Popup(context, context.CreatePointer());
        }
    }
}