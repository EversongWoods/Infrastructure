/*
<copyright file="BGRuntimeFieldManagerLong.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    [BGFieldManager(FieldType = typeof(BGFieldLongContract))]
    public class BGRuntimeFieldManagerLong : BGRuntimeFieldManagerWithButton
    {
        protected override void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) => Popup(context, cellPointer);

        public static void Popup(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer) => SetValuePopup(cellPointer, context.DefaultPopupControlStyle, value => long.TryParse(value, out var newValue) ? (object)newValue : null);
    }
}