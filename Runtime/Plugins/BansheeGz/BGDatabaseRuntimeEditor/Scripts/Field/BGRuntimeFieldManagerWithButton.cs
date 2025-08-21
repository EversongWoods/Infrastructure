/*
<copyright file="BGRuntimeFieldManagerWithButton.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    public abstract class BGRuntimeFieldManagerWithButton : BGRuntimeFieldManager
    {
        public override void Edit(BGFieldCellContext context)
        {
            if(!ButtonGui(context)) return;
            OnClick(context, context.CreatePointer());
        }

        protected virtual bool ButtonGui(BGFieldCellContext context)
        {
            context.styles[0] = context.DefaultButtonCellStyle; 
            if (!BGRuntimeEntitiesTableCustomProcessor.PreProcess(context))
            {
                var buttonValue = GetButtonText(context);
                var clicked = GUILayout.Button(buttonValue, context.styles[0], context.options);
                BGRuntimeEntitiesTableCustomProcessor.PostProcess(context);
                return clicked;
            }
            return false;
        }

        protected abstract void OnClick(BGRuntimeTableContext context, BGFieldCellContext.CellPointer cellPointer);

        protected virtual string GetButtonText(BGFieldCellContext context) => context.field.ToString(context.entity.Index);

        protected static void Label(string message, GUIStyle labelStyle) => GUILayout.Label(message, labelStyle, GUILayout.Width(labelStyle.CalcSize(new GUIContent(message)).x));

        protected static void TextField(ref string value, GUIStyle style) => value = GUILayout.TextField(value, style);

        public static void SetValuePopup(BGFieldCellContext.CellPointer cellPointer, GUIStyle style, Func<string, object> trySetValue)
        {
            var value = "" + cellPointer.Value;
            var focus = new BGTransferFocus();
            BGRuntimeDatabaseEditor.Popup(200, 40, "Set value", () =>
            {
                focus.Start();
                TextField(ref value, style);
                focus.End();
                return false;
            }, () =>
            {
                var newValue = trySetValue(value);
                if(newValue!=null) cellPointer.Value = newValue;
            });
        }
    }
}