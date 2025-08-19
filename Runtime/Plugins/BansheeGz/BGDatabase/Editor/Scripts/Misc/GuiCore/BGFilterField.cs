/*
<copyright file="BGFilterField.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFilterField<T> : BGView where T : BGEntity
    {
        private readonly GUIStyle labelActiveStyle;
        private readonly GUIStyle labelStyle;
        private GUIStyle fieldStyle;


        public string Value;

        private readonly string tooltip;
        private readonly string name;

        private readonly long labelWidth;
        private readonly long fieldWidth;

        private readonly Action changed;

        public BGFilterField(string name, string tooltip, long labelWidth, long fieldWidth, Action changed = null)
        {
            this.tooltip = tooltip;
            this.name = name;
            this.labelWidth = labelWidth;
            this.fieldWidth = fieldWidth;
            this.changed = changed;

            labelActiveStyle = new GUIStyle { normal = { textColor = Color.red } };
            labelStyle = new GUIStyle();
        }

        public bool On => !string.IsNullOrEmpty(Value);

        public override void Gui()
        {
            BGEditorUtility.Assign(ref fieldStyle, () => new GUIStyle("SearchTextField"));

            BGEditorUtility.Horizontal(new GUIStyle("Box"), () =>
            {
                if (string.IsNullOrEmpty(Value)) EditorGUILayout.LabelField(new GUIContent(name + "[off]:", tooltip), labelStyle, GUILayout.Width(labelWidth));
                else EditorGUILayout.LabelField(new GUIContent(name + " [on]:", tooltip), labelActiveStyle, GUILayout.Width(labelWidth));

                var newValue = EditorGUILayout.TextField(Value, fieldStyle, GUILayout.Width(fieldWidth));

                if (!string.Equals(Value, newValue))
                {
                    Value = newValue;
                    changed?.Invoke();
                }

                using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(Value)))
                {
                    if (BGEditorUtility.Button("Clear"))
                    {
                        Value = null;
                        GUIUtility.keyboardControl = 0; //refresh
                    }
                }
            });
        }

        public List<T> Filter(List<T> list)
        {
            if (!On) return list;
            if (string.IsNullOrEmpty(Value)) return list;

            return list.FindAll(entity =>
            {
                if (string.IsNullOrEmpty(entity.Name)) return false;
                return entity.Name.IndexOf(Value, StringComparison.OrdinalIgnoreCase) >= 0;
            });
        }
    }
}