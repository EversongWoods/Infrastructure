/*
<copyright file="BGTextAreaFieldEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static partial class BGTextAreaFieldEditor
    {
        private static Vector2 pos;

        public static void Gui(BGEntityViewContext entityContext, BGEntity entity, BGField<string> field) => Gui(null, entityContext, entity, field, ref pos);
        public static void Gui(BGTableFocusController.TransferFocus focus, BGEntityViewContext entityContext, BGEntity entity, BGField<string> field) => Gui(focus, entityContext, entity, field, ref pos);

        public static void Gui(BGEntityViewContext entityContext, BGEntity entity, BGField<string> field, ref Vector2 scrollPos) => Gui(null, entityContext, entity, field, ref scrollPos);

        public static void Gui(BGTableFocusController.TransferFocus focus, BGEntityViewContext entityContext, BGEntity entity, BGField<string> field, ref Vector2 scrollPos)
        {
            EditorGUILayout.LabelField(entity.Name + "." + field.Name, BGStyle.CellHeader);

            var value = field[entity.Index];//entity.Get<string>(field);

            // var newValue = EditorGUILayout.TextArea(value, new GUIStyle(BGStyle.Editor_textArea) {stretchHeight = true, stretchWidth = true});
            var newValue = TextArea(focus, value, new GUIStyle(BGStyle.Editor_textArea) { stretchHeight = true, stretchWidth = true }, ref scrollPos, GUILayout.ExpandHeight(true));

            if (string.Equals(value, newValue)) return;

            entityContext.SetLastUpdatedFieldId(field.Id);
            entity.Set(field, newValue);
            
        }


        public static string TextArea(string value, GUIStyle style, ref Vector2 scrollPos, int height) => TextArea(null, value, style, ref scrollPos, GUILayout.Height(height));

        public static string TextArea(string value, GUIStyle style, ref Vector2 scrollPos, params GUILayoutOption[] options) => TextArea(null, value, style, ref scrollPos, options);

        public static string TextArea(BGTableFocusController.TransferFocus focus, string value, GUIStyle style, ref Vector2 scrollPos, params GUILayoutOption[] options)
        {
            BGScrollView.BeginScroll(false, false, ref scrollPos, null, options);
            focus?.Start();
            var result = EditorGUILayout.TextArea(value, style, GUILayout.ExpandHeight(true));
            focus?.End();
            BGScrollView.EndScroll();
            return result;
        }
    }
}