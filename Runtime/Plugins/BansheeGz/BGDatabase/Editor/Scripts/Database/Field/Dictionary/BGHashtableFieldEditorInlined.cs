/*
<copyright file="BGHashtableFieldEditorInlined.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;

namespace Origine.BGDatabase.Editor
{
    public class BGHashtableFieldEditorInlined : BGHashtableFieldEditorA
    {
        public BGHashtableFieldEditorInlined(BGField field, BGFieldManagerA manager, Func<BGFieldHashtableValuesTable.Entry, object> getter, Action<BGFieldHashtableValuesTable.Entry, object> setter) :
            base(field, manager, getter, setter)
        {
        }

        public override void Gui(BGFieldViewContext context, BGFieldHashtableValuesTable.Entry val)
        {
            var oldValue = getter(val);
            field.SetValue(0, oldValue);
            Manager.Edit(entityContext, field, field.Meta.GetEntity(0), context);
            setter(val, field.GetValue(0));
            modified = modified || !Equals(oldValue, getter(val));
        }
    }
}