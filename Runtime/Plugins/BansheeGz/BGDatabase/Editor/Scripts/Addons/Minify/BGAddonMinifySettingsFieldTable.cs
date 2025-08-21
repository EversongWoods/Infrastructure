/*
<copyright file="BGAddonMinifySettingsFieldTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGAddonMinifySettingsFieldTable : BGTableView<BGField>
    {
        private float nameWidth = 160;
        private float typeWidth = 150;

        public BGAddonMinifySettingsFieldTable(BGMetaEntity meta, BGAddonMinify addon) : base(null, null)
        {
            HeightProvider = () => 400;
            Provider = () => meta.FindFields();

            Add(new ColumnString("Field", field => field.Name)
            {
                GetWidth = () => nameWidth,
                SetWidth = w => nameWidth = Math.Max(w, 100),
            });
            Add(new ColumnString("Type", field => BGAttribute.GetName(field.GetType()) ?? field.GetType().Name)
            {
                GetWidth = () => typeWidth,
                SetWidth = w => typeWidth = Math.Max(w, 100),
            });

            Add(new Column("Included?")
            {
                Gui = (field, context) =>
                {
                    var metaSettings = addon.Settings.GetMetaSettings(field.MetaId);
                    var notReason = addon.Settings.GetExclusionReason(field);
                    var included = notReason == null;
                    var newValue = GUILayout.Toggle(included,
                        new GUIContent(included ? "Yes" + (field.System || !string.IsNullOrEmpty(field.Addon) 
                                ? " (system field can not be excluded)" 
                                : metaSettings != null && metaSettings.GetFieldSettings(field.Id) == null ? " (by default)" : "") : "No (" + notReason + ")"),
                        BGStyle.CellToggleLB, context.Options);
                    
                    if (newValue != included)
                    {
                        var fieldSettings = metaSettings.GetFieldSettings(field.Id);
                        fieldSettings.SetIncluded(newValue);
                        addon.FireChange();
                    }

                    if (BGEditorUtility.EventIsRepaint)
                    {
                        GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(),
                            included ? BGPaneDsSOSettingsTable.YesTexture : BGPaneDsSOSettingsTable.NoTexture, new Rect(0, 0, 1, 1));
                    }
                },
                IsDisabled = field =>
                {
                    if(field.System || !string.IsNullOrEmpty(field.Addon)) return true; 
                    var metaSettings = addon.Settings.GetMetaSettings(field.MetaId);
                    if (metaSettings == null) return true;
                    var fieldSettings = metaSettings.GetFieldSettings(field.Id);
                    return fieldSettings == null;
                },
                GetWidth = () => 300,
                Tooltip = () => "Is the field is included in code generation?",
            });

            Add(new Column("Custom settings")
            {
                Gui = (field, context) =>
                {
                    var metaSettings = addon.Settings.GetMetaSettings(field.MetaId);
                    if (metaSettings == null) GUILayout.Label("No meta settings", BGStyle.CellLB, context.Options);
                    else
                    {
                        var settings = metaSettings.GetFieldSettings(field.Id);
                        if (GUILayout.Button(settings == null ? "Create" : "Remove", BGStyle.CellButtonLB, context.Options))
                        {
                            if (settings == null) metaSettings.EnsureFieldSettings(field.Id);
                            else metaSettings.RemoveFieldIdSettings(field.Id);
                            addon.FireChange();
                        }
                    }
                },
                IsDisabled = f =>
                {
                    if(f.System || !string.IsNullOrEmpty(f.Addon)) return true;
                    return addon.Settings.GetExclusionReason(f.Meta) != null || addon.Settings.GetMetaSettings(f.MetaId) == null;
                },
                GetWidth = () => 130,
                Tooltip = () => "Create/remove custom field settings for this particular field",
            });
        }
    }
}