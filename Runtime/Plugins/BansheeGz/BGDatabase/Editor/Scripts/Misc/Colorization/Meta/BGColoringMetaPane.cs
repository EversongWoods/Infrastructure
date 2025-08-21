/*
<copyright file="BGColoringMetaPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringMetaPane : BGView
    {
        private readonly BGListView<BGMetaEntity> list;

        private BGMetaEntity meta;

        public BGColoringMetaPane(BGListView<BGMetaEntity> list)
        {
            this.list = list;
            list.OnSelect = m =>
            {
                meta = m;
            };
        }

        private void ShowMode()
        {
            var settings = BGColoringSettings.Model.GetMetaSetting(meta.Id);
            var currentValue = settings?.Mode ?? BGColoringModelMeta.BGColoringModeEnum.NoColor;
            var newValue = (BGColoringModelMeta.BGColoringModeEnum) EditorGUILayout.EnumPopup(currentValue, BGStyle.Editor_MiniPopup);
            if (currentValue != newValue)
            {
                switch (newValue)
                {
                    case BGColoringModelMeta.BGColoringModeEnum.NoColor:
                    {
                        BGColoringSettings.Model.RemoveMetaSetting(meta.Id);
                        break;
                    }
                    case BGColoringModelMeta.BGColoringModeEnum.SolidColor:
                    {
                        settings = settings ?? BGColoringSettings.Model.EnsureMetaSetting(meta.Id);
                        settings.Mode = BGColoringModelMeta.BGColoringModeEnum.SolidColor;
                        settings.Color = new Color(1, 0, 0, 0.2f);
                        BGColoringSettings.MarkDirty();
                        break;
                    }
                }
                
            }
        }

        public override void Gui()
        {
            if (meta == null)
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("<- Select a meta");
                    GUILayout.FlexibleSpace();
                });
            }
            else
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label(meta.Name);
                    ShowMode();
                    GUILayout.FlexibleSpace();
                });
                var settings = BGColoringSettings.Model.GetMetaSetting(meta.Id);
                if (settings != null)
                {
                    if (settings.Mode==BGColoringModelMeta.BGColoringModeEnum.SolidColor)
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
}