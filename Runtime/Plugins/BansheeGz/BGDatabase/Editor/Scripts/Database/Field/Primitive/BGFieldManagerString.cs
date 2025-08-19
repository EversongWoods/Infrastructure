/*
<copyright file="BGFieldManagerString.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerString : BGFieldManagerInlinedA<string>
    {
        private readonly bool richText;

        public bool RichText => richText;

        public BGFieldManagerString() => richText = BGEditorPrefs.RichText;

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (!richText) base.Edit(context, field, entity, fieldContext);
            else EditWithRichText(context, field, entity, fieldContext);
        }

        private void EditWithRichText(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var myField = (BGField<string>)field;
            var value = myField[entity.Index];
            var newValue = EditWithRichText(fieldContext, myField.Id.ToString() + entity.Index, value);
            if (!Equals(value, newValue)) myField[entity.Index] = newValue;
        }

        public string EditWithRichText(BGFieldViewContext fieldContext, string controlName, string value)
        {
            GUI.SetNextControlName(controlName);
            var style = GetStyle(fieldContext, value);
            if (GUI.GetNameOfFocusedControl() != controlName) style = new GUIStyle(style) { richText = true };
            var newValue = EditorGUILayout.TextField(value, style, fieldContext.Options);
            if (string.IsNullOrEmpty(newValue)) newValue = null;
            return newValue;
        }

        protected override string ShowEditor(string value, BGFieldViewContext fieldContext) => Show(value, fieldContext);

        public string Show(string value, BGFieldViewContext fieldContext)
        {
            var val = EditorGUILayout.TextField(value, GetStyle(fieldContext, value), fieldContext.Options);
            return string.IsNullOrEmpty(val) ? null : val;
        }

        private GUIStyle GetStyle(BGFieldViewContext fieldContext, string value)
        {
            var style = string.IsNullOrEmpty(value)
                ? fieldContext.Last
                    ? BGStyle.CellNoValue
                    : BGStyle.CellNoValueLB
                : fieldContext.Last
                    ? BGStyle.Cell
                    : BGStyle.CellLB;
            return style;
        }
    }
}