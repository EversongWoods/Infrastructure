/*
<copyright file="BGFieldManagerLocaleText.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerLocaleText : BGFieldManagerText
    {
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            //this call ensures data is loaded properly and show error if needed
            if (!BGFieldManagerLocaleString.IsActionValid(() => field.GetValue(entity.Index), fieldContext.Options, fieldContext.Last)) return;

            base.Edit(context, field, entity, fieldContext);
        }
    }
}