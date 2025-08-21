/*
<copyright file="BGRuntimeFieldManagerListString.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldListStringContract))]
    public class BGRuntimeFieldManagerListString : BGRuntimeFieldManagerListA
    {
        private string newValue;

        protected override void AddPanel(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            BGRuntimeUtility.Horizontal(() =>
            {
                newValue = GUILayout.TextField(newValue, context.DefaultPopupControlStyle);
                if (GUILayout.Button("Add", context.DefaultPopupButtonStyle))
                {
                    var val = (List<string>)cellPointer.Value;
                    if (val == null) val = new List<string>();
                    val.Add(newValue);
                    cellPointer.Value = val;
                }
            });
        }
    }
}