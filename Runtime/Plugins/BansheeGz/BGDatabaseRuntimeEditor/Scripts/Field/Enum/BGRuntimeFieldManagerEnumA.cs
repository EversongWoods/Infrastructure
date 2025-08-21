/*
<copyright file="BGRuntimeFieldManagerEnumA.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    public abstract class BGRuntimeFieldManagerEnumA : BGRuntimeFieldManagerWithButton
    {
        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer)
        {
            var exit = false;
            var values = Enum.GetValues(((BGFieldEnumI) cellPointer.Field).EnumType);
            var scrollPane = new BGRuntimeScrollView(() =>
            {
                var buttonStyle = context.DefaultPopupButtonStyle;
                foreach (var value in values)
                {
                    if (GUILayout.Button(value.ToString(), buttonStyle))
                    {
                        cellPointer.Value = value;
                        exit = true;
                    }
                }
            });
            BGRuntimeDatabaseEditor.Popup(400, 400, "Set value", () =>
            {
                scrollPane.Gui();
                return exit;
            });
        }
    }
}