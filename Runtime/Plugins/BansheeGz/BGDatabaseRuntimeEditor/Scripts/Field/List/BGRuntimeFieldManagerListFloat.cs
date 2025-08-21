/*
<copyright file="BGRuntimeFieldManagerListFloat.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldListFloatContract))]
    public class BGRuntimeFieldManagerListFloat : BGRuntimeFieldManagerListA
    {
        private string newValue;

        protected override void AddPanel(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            BGRuntimeUtility.Horizontal(() =>
            {
                newValue = GUILayout.TextField(newValue, context.DefaultPopupControlStyle);
                if (GUILayout.Button("Add", context.DefaultPopupButtonStyle))
                {
                    if (float.TryParse(newValue, out var x))
                    {
                        var val = (List<float>)cellPointer.Value;
                        if (val == null) val = new List<float>();
                        val.Add(x);
                        cellPointer.Value = val;
                    }
                }
            });
        }
    }
}