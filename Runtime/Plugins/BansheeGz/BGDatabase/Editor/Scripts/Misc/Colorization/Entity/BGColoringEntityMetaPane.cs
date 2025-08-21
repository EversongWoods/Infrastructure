/*
<copyright file="BGColoringEntityMetaPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringEntityMetaPane : BGColoringCellPane
    {
        private readonly BGListView<BGMetaEntity> list;

        private BGMetaEntity meta;

        public BGColoringEntityMetaPane(BGListView<BGMetaEntity> list, BGColoringWindow window) : base(window)
        {
            this.list = list;
            list.OnSelect = m => { meta = m; };
        }

        private void ShowMode()
        {
            var settings = BGColoringSettings.Model.GetEntitySetting(meta.Id);
            var currentValue = settings?.Mode ?? BGColoringModelEntity.BGColoringModeEnum.NoColor;
            var newValue = (BGColoringModelEntity.BGColoringModeEnum)EditorGUILayout.EnumPopup(currentValue, BGStyle.Editor_MiniPopup);
            if (currentValue != newValue)
            {
                switch (newValue)
                {
                    case BGColoringModelEntity.BGColoringModeEnum.NoColor:
                    {
                        BGColoringSettings.Model.RemoveEntitySetting(meta.Id);
                        break;
                    }
                    case BGColoringModelEntity.BGColoringModeEnum.EnumValueBased:
                    case BGColoringModelEntity.BGColoringModeEnum.SingleRelationBased:
                    case BGColoringModelEntity.BGColoringModeEnum.Code:
                    case BGColoringModelEntity.BGColoringModeEnum.Graph:
                    {
                        settings = settings ?? BGColoringSettings.Model.EnsureEntitySetting(meta.Id);
                        settings.Mode = newValue;
                        BGColoringSettings.MarkDirty();
                        break;
                    }
                }
                BGColoringSettings.MarkDirty();
                BGColoringWindow.InitAll();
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

                var settings = BGColoringSettings.Model.GetEntitySetting(meta.Id);
                if (settings != null)
                {
                    ShowPriority(settings);
                    switch (settings.Mode)
                    {
                        case BGColoringModelEntity.BGColoringModeEnum.EnumValueBased:
                        {
                            ShowEnumGui(settings, meta);
                            break;
                        }
                        case BGColoringModelEntity.BGColoringModeEnum.SingleRelationBased:
                            ShowRelationGui(settings, meta);
                            break;
                        case BGColoringModelEntity.BGColoringModeEnum.Code:
                            ShowProviderGui(settings);
                            break;
                        case BGColoringModelEntity.BGColoringModeEnum.Graph:
                            ShowGraphGui(settings);
                            break;
                    }
                }
            }
        }
    }
}