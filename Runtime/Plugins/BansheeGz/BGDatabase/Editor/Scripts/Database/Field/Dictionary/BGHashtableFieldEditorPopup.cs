/*
<copyright file="BGHashtableFieldEditorPopup.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;

namespace Origine.BGDatabase.Editor
{
    public class BGHashtableFieldEditorPopup : BGHashtableFieldEditorA
    {
        private BGFieldHashtableValuesTable.Entry currentVal;
        private BGFieldHashtableValuesTable.Entry edited;

        private readonly string editFieldName;

        public BGHashtableFieldEditorPopup(BGField field, BGFieldManagerA manager, Func<BGFieldHashtableValuesTable.Entry, object> getter, Action<BGFieldHashtableValuesTable.Entry, object> setter) :
            base(field, manager, getter, setter)
        {
            editFieldName = field.Name + "e";
            field.Meta.Repo.Events.On = true;
            ((BGFieldManagerA.PopupEditorI)manager).OnOpen += OnOpenPressed;
        }

        public override void Dispose()
        {
            ((BGFieldManagerA.PopupEditorI)Manager).OnOpen -= OnOpenPressed;
        }

        private void OnOpenPressed(object sender, BGField f, BGEntity entity)
        {
            var events = field.Meta.Repo.Events;
            var editField = field.Meta.GetField(editFieldName, false);
            if (editField != null)
            {
                editField.ValueChanged -= DelegateUpdated;
                editField.Delete();
            }

            var defaultName = field.Name;
            field.Name = editFieldName;
            editField = field;
            editField.ValueChanged += DelegateUpdated;

            var config = editField.ConfigToBytes();
            field = BGField.Create(editField.Meta, editField.GetType().AssemblyQualifiedName, BGId.NewId, defaultName,
                config == null ? new ArraySegment<byte>(Array.Empty<byte>()) : new ArraySegment<byte>(config), false, null, null, false);

            edited = currentVal;
        }

        public override void Gui(BGFieldViewContext context, BGFieldHashtableValuesTable.Entry val)
        {
            currentVal = val;
            field.SetValue(0, getter(val));
            Manager.Edit(entityContext, field, field.Meta.GetEntity(0), context);
            currentVal = null;
        }

        private void DelegateUpdated(object sender, BGEventArgsField e)
        {
            if (edited != null)
            {
                modified = true;
                setter(edited, e.Entity.Meta.GetField(e.FieldId).GetValue(0));
            }
        }
    }
}