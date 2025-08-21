/*
<copyright file="BGEntityFilterPresetsTableGui.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEntityFilterPresetsTableGui
    {
        private readonly Action onChange;
        private readonly BGEntityFilterPresets presets;

        public BGEntityFilterPresets Presets => presets;

        public BGEntityFilterPresetsTableGui(BGEntityFilterPresets presets, Action onChange)
        {
            this.presets = presets;
            this.onChange = onChange;
        }

        public void Gui()
        {
            var active = presets.Current;
            if (!BGEditorUtility.Button(active == null ? "[Select preset]" : active.DisplayName, 100)) return;
            // BGEditorUtility.ExitIf(presets.Count == 0, "You did not created any preset yet. Please create at least one preset first");
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("[No preset]"), active == null, () =>
            {
                presets.PresetIndex = 0;
                OnChange();
            });
            for (var i = 0; i < presets.Count; i++)
            {
                var preset = presets.Get(i);
                var index = i;
                menu.AddItem(new GUIContent(preset.DisplayName), active == preset, () =>
                {
                    presets.PresetIndex = index + 1;
                    OnChange();
                });
            }

            menu.ShowAsContext();
        }


        /*
        public void GuiOld()
        {
            var presetNames = new List<string>() {"[Select preset]"};
            presetNames.AddRange(presets.ConvertAll(root => string.IsNullOrEmpty(root.DName) ? "[no name]" : root.DName));
            var newIndex = EditorGUILayout.Popup(presetIndex, presetNames.ToArray(), BGStyle.Editor_MiniPopup, GUILayout.Width(100));
            if (newIndex != presetIndex)
            {
                presetIndex = newIndex;
                OnChange();
            }
        }*/

        private void OnChange()
        {
            onChange?.Invoke();
        }
    }
}