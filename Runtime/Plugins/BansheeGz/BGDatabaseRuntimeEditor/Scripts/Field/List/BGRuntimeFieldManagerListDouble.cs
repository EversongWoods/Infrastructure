/*
<copyright file="BGRuntimeFieldManagerListDouble.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldListDoubleContract))]
    public class BGRuntimeFieldManagerListDouble : BGRuntimeFieldManagerListA
    {
        private string newValue;

        protected override void AddPanel(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            BGRuntimeUtility.Horizontal(() =>
            {
                newValue = GUILayout.TextField(newValue, context.DefaultPopupControlStyle);
                if (GUILayout.Button("Add", context.DefaultPopupButtonStyle))
                {
                    if (double.TryParse(newValue, out var x))
                    {
                        var val = (List<double>)cellPointer.Value;
                        if (val == null) val = new List<double>();
                        val.Add(x);
                        cellPointer.Value = val;
                    }
                }
            });
        }
    }
}