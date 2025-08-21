/*
<copyright file="BGFieldManagerString.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerString : BGFieldManagerInlinedA<string>
    {
        protected readonly bool richText;
        protected bool DoNotSupportMultiline;
        public bool RichText => richText;

        public BGFieldManagerString() => richText = BGEditorPrefs.RichText;

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (!DoNotSupportMultiline) MultilineBefore();
            var typedField = (BGField<string>)field;
            if (!richText) base.Edit(context, field, entity, fieldContext);
            else EditWithRichText(context, typedField, entity, fieldContext);
            if (!DoNotSupportMultiline) MultilineAfter(context, typedField, entity);
        }

        protected void EditWithRichText(BGEntityViewContext context, BGField<string> field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var value = field[entity.Index];
            var newValue = EditWithRichText(fieldContext, field.Id.ToString() + entity.Index, value);
            if (!Equals(value, newValue)) field[entity.Index] = newValue;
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

        internal static GUIStyle GetStyle(BGFieldViewContext fieldContext, string value)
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

        public static void MultilineBefore() => BGMultilineStringEditor.Before();

        public static void MultilineAfter(BGEntityViewContext context, BGField<string> typedField, BGEntity entity)
        {
            if (BGMultilineStringEditor.Active) BGMultilineStringEditor.After(context, typedField, entity);
            if (BGEditorUtility.EventIsRepaint)
            {
                var value = typedField[entity.Index];
                if (value != null && value.IndexOf('\n') != -1)
                {
                    var lastRect = GUILayoutUtility.GetLastRect();
                    GUI.Label(new Rect(lastRect.xMax - 10, lastRect.y - 4, 10, 12), new GUIContent("*", value), BGStyle.Editor_label);
                }
            }
        }
    }
}