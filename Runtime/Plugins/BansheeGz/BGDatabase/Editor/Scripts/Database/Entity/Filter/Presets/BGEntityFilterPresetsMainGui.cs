/*
<copyright file="BGEntityFilterPresetsMainGui.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityFilterPresetsMainGui
    {
        private readonly Action onChange;
        private readonly Action onUpdate;
        private readonly BGEntityFilterPresets presets;
        private string presetName;

        public BGEntityFilterPresets Presets => presets;

        public BGEntityFilterPresetsMainGui(BGEntityFilterPresets presets, Action onChange, Action onUpdate)
        {
            this.presets = presets;
            this.onChange = onChange;
            this.onUpdate = onUpdate;
            var current = presets.Current;
            if (current != null) presetName = current.DName;
        }

        public void Gui()
        {
            var presetNames = new List<string>() { "[No preset]" };
            presetNames.AddRange(presets.Presets.ConvertAll(root => string.IsNullOrEmpty(root.DName) ? "[no name]" : root.DName));
            var newIndex = EditorGUILayout.Popup(presets.PresetIndex, presetNames.ToArray(), BGStyle.Editor_MiniPopup, GUILayout.Width(100));
            if (newIndex != presets.PresetIndex)
            {
                presets.PresetIndex = newIndex;
                var currentFunction = presets.Current;
                presetName = currentFunction == null ? "" : currentFunction.DName;
                OnChange();
            }

            BGEditorUtility.Label("Name");
            presetName = GUILayout.TextField(presetName ?? "", BGStyle.Editor_textField, GUILayout.Width(100));
            var current = presets.Current;
            if (current == null)
            {
                if (BGEditorUtility.Button("Add preset"))
                {
                    presets.Add(new BGFilterFunctionRoot(presets.MetaId) { DName = presetName });
                    presets.PresetIndex = presets.Count;
                    presets.Save();
                    OnChange();
                }
            }
            else
            {
                if (BGEditorUtility.Button("Save"))
                {
                    current.DName = presetName;
                    onUpdate?.Invoke();
                    presets.Save();
                    GUIUtility.ExitGUI();
                }

                if (BGEditorUtility.Button("Delete"))
                {
                    presets.Remove(presets.PresetIndex - 1);
                    presets.PresetIndex = 0;
                    presetName = "";
                    presets.Save();
                    OnChange();
                }
            }
        }

        private void OnChange()
        {
            onChange?.Invoke();
            GUIUtility.ExitGUI();
        }
    }
}