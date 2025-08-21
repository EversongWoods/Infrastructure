/*
<copyright file="BGRuntimeFieldManagerColorNullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldColorNullableContract))]
    public class BGRuntimeFieldManagerColorNullable : BGRuntimeFieldManagerNullable<Color>
    {
        protected override void EditValue(BGFieldCellContext context, GUILayoutOption[] options)
        {
            if (BGRuntimeFieldManagerColor.DrawColor(new BGFieldCellContext { options = options }, (Color)GetValue(context))) BGRuntimeFieldManagerColor.Popup(context, context.CreatePointer());
        }
    }
}