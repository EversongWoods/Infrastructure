/*
<copyright file="BGColoringEnumPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringEnumPane : BGView
    {
        private readonly BGColoringModelCell model;
        private readonly BGButtonGroup group;
        public Enum current;
        public BGColoringEnumPane(BGColoringEnumList list, BGColoringModelCell model)
        {
            this.model = model;
                        
            group = new BGButtonGroup(
                new GUIContent[] { new GUIContent("Off"), new GUIContent("On") },
                new int[] { 60, 60 },
                OnModeChange
            );
            
            list.OnSelect = m =>
            {
                current = m;
                if (current != null) group.Current = model.EnumModelNotNull.GetEnumSetting(current) == null ? 0 : 1;
            };
        }
        
        private void OnModeChange()
        {
            switch (group.Current)
            {
                case 0:
                {
                    model.EnumModelNotNull.RemoveEnumSetting(current);
                    break;
                }
                case 1:
                {
                    var settings = model.EnumModelNotNull.EnsureEnumSetting(current);
                    settings.Color = new Color(1, 0, 0, 0.2f);
                    BGColoringSettings.MarkDirty();
                    break;
                }
            }
        }
        public override void Gui()
        {
            if (current == null)
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("<- Select enum constant");
                    GUILayout.FlexibleSpace();
                });
            }
            else
            {
                group.Gui();
                var settings= model.EnumModelNotNull.GetEnumSetting(current);
                if (settings != null)
                {
                    var newColor = EditorGUILayout.ColorField(new GUIContent("Color"), settings.Color);
                    if (settings.Color != newColor)
                    {
                        settings.Color = newColor;
                        BGColoringSettings.MarkDirty();
                    }
                }
            }
        }
    }
}