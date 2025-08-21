/*
<copyright file="BGRuntimeFieldManagerListLong.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldListLongContract))]
    public class BGRuntimeFieldManagerListLong : BGRuntimeFieldManagerListA
    {
        private string newValue;

        protected override void AddPanel(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            BGRuntimeUtility.Horizontal(() =>
            {
                newValue = GUILayout.TextField(newValue, context.DefaultPopupControlStyle);
                if (GUILayout.Button("Add", context.DefaultPopupButtonStyle))
                {
                    if (long.TryParse(newValue, out var x))
                    {
                        var val = (List<long>)cellPointer.Value;
                        if (val == null) val = new List<long>();
                        val.Add(x);
                        cellPointer.Value = val; 
                    }
                }
            });
        }
    }
}