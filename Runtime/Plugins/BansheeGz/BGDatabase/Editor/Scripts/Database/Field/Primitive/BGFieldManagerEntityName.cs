/*
<copyright file="BGFieldManagerEntityName.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerEntityName : BGFieldManagerString
    {
        public BGFieldManagerEntityName() => DoNotSupportMultiline = true;

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var grabFocus = context?.Widget is BGTableFocusController.FocusOwner owner && owner.FocusController.RowId == entity.Id;
            BGTableFocusController.FocusControlStart(grabFocus);
            base.Edit(context, field, entity, fieldContext);
            BGTableFocusController.FocusControlEnd(grabFocus);
        }
    }
}