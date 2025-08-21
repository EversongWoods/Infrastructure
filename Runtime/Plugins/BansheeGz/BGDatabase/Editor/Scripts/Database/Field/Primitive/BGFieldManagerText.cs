/*
<copyright file="BGFieldManagerText.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerText : BGFieldManagerWithButtonA
    {
        protected override Vector2 PopupSize => new Vector2(700, 300);

        private Vector2 scrollPos;
        private BGTableFocusController.TransferFocus focus;

        private readonly bool richText;
        public BGFieldManagerText()
        {
            OnOpen += Opened;
            richText = BGEditorPrefs.RichText;
        }


        private void Opened(object arg1, BGField field, BGEntity entity)
        {
            /*
            var typedField = (BGField<string>)field;
            var value = typedField[entity.Index];
            focus = string.IsNullOrEmpty(value) ? new BGTableFocusController.TransferFocus() : null;
        */
            focus = new BGTableFocusController.TransferFocus();
        }

        protected override void PopupGui(BGEntity entity, BGField field) => BGTextAreaFieldEditor.Gui(focus, entityContext, entity, (BGField<string>)field);

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (field.CustomStringFormatSupported) return BGUtil.ToString(field, entity.Index);

            return ((BGField<string>)field)[entity.Index];
        }
        protected override GUIStyle GetMyButtonStyle(bool last, bool hasValue)
        {
            var style = base.GetMyButtonStyle(last, hasValue);
            return !richText ? style : new GUIStyle(style) { richText = true };
        }
        protected override bool HasValue(BGField field, BGEntity entity)
        {
            var value = ((BGField<string>)field)[entity.Index];
            return !string.IsNullOrEmpty(value);
        }
    }
}