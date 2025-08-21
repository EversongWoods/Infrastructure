/*
<copyright file="BGRuntimeFieldManagerKeyCode.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldKeyCodeContract))]
    public class BGRuntimeFieldManagerKeyCode : BGRuntimeFieldManagerWithButton
    {
        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) => Popup(context, cellPointer);

        public static void Popup(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var exit = false;
            var values = Enum.GetValues(typeof(KeyCode)).Cast<KeyCode>();
            var scrollPane = new BGRuntimeScrollView(() =>
            {
                foreach (var value in values)
                {
                    if (GUILayout.Button(value.ToString(), context.DefaultPopupButtonStyle))
                    {
                        cellPointer.Value = value;
                        exit = true;
                    }
                }
            });
            BGRuntimeDatabaseEditor.Popup(200, 400, "Set value", () =>
            {
                scrollPane.Gui();
                return exit;
            });
        }
    }
}