/*
<copyright file="BGColoringFieldPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringFieldPane : BGColoringCellPane
    {
        private readonly BGColoringFieldTree tree;

        private BGField field;

        public BGColoringFieldPane(BGColoringWindow window, BGColoringFieldTree tree) : base(window)
        {
            this.tree = tree;
            tree.OnSelect = m =>
            {
                if (!(m is BGField f)) field = null;
                else
                {
                    field = f;
                }
            };
        }

        private void ShowMode()
        {
            var metaSettings = BGColoringSettings.Model.GetFieldsSetting(field.MetaId);
            BGColoringModelField settings = null;
            if (metaSettings != null) settings = metaSettings.GetFieldSetting(field.Id);   
            var currentValue = settings?.Mode ?? BGColoringModelField.BGColoringModeEnum.NoColor;
            var newValue = (BGColoringModelField.BGColoringModeEnum) EditorGUILayout.EnumPopup(currentValue, BGStyle.Editor_MiniPopup);
            if (currentValue != newValue)
            {
                switch (newValue)
                {
                    case BGColoringModelField.BGColoringModeEnum.NoColor:
                    {
                        metaSettings?.RemoveFieldSetting(field.Id);
                        break;
                    }
                    case BGColoringModelField.BGColoringModeEnum.SolidColor:
                    case BGColoringModelField.BGColoringModeEnum.EnumValueBased:
                    case BGColoringModelField.BGColoringModeEnum.SingleRelationBased:
                    case BGColoringModelField.BGColoringModeEnum.Code:
                    case BGColoringModelField.BGColoringModeEnum.Graph:
                    {
                        metaSettings = metaSettings ?? BGColoringSettings.Model.EnsureFieldsSetting(field.MetaId);
                        settings = settings ?? metaSettings.EnsureFieldSetting(field.Id);
                        switch (newValue)
                        {
                            case BGColoringModelField.BGColoringModeEnum.SolidColor:
                                settings.Mode = BGColoringModelField.BGColoringModeEnum.SolidColor;
                                settings.Color = new Color(1, 0, 0, 0.2f);
                                break;
                            case BGColoringModelField.BGColoringModeEnum.EnumValueBased:
                            case BGColoringModelField.BGColoringModeEnum.SingleRelationBased:
                            case BGColoringModelField.BGColoringModeEnum.Code:
                            case BGColoringModelField.BGColoringModeEnum.Graph:
                                settings.Mode = newValue;
                                break;
                        }
                        break;
                    }
                }
                BGColoringSettings.MarkDirty();
                BGColoringWindow.InitAll();
            }
        }

        public override void Gui()
        {
            if (field == null)
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("<- Select a field");
                    GUILayout.FlexibleSpace();
                });
            }
            else
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label(field.FullName);
                    ShowMode();
                    GUILayout.FlexibleSpace();
                });
                var fieldsSettings = BGColoringSettings.Model.GetFieldsSetting(field.MetaId);
                if (fieldsSettings != null)
                {
                    var settings = fieldsSettings.GetFieldSetting(field.Id);
                    if (settings != null)
                    {
                        ShowPriority(settings);
                        switch (settings.Mode)
                        {
                            case BGColoringModelField.BGColoringModeEnum.SolidColor:
                                var newColor = EditorGUILayout.ColorField(new GUIContent("Color"), settings.Color);
                                if (settings.Color != newColor)
                                {
                                    settings.Color = newColor;
                                    BGColoringSettings.MarkDirty();
                                }

                                break;
                            case BGColoringModelField.BGColoringModeEnum.EnumValueBased:
                                ShowEnumGui(settings, field.Meta);
                                break;
                            case BGColoringModelField.BGColoringModeEnum.SingleRelationBased:
                                ShowRelationGui(settings, field.Meta);
                                break;
                            case BGColoringModelField.BGColoringModeEnum.Code:
                                ShowProviderGui(settings);
                                break;
                            case BGColoringModelField.BGColoringModeEnum.Graph:
                                ShowGraphGui(settings);
                                break;
                        }
                    }
                }
            }
        }
    }
}