/*
<copyright file="BGPaneDsSOSettingsFieldsTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneDsSOSettingsFieldsTable : BGTableView<BGField>
    {
        private float nameWidth = 160;

        public BGPaneDsSOSettingsFieldsTable(BGMetaEntity meta, BGDsSO ds) : base(null, null)
        {
            HeightProvider = () => 400;
            Provider = () => meta.FindFields();

            Add(new ColumnString("Field", field => field.Name)
            {
                GetWidth = () => nameWidth,
                SetWidth = w => nameWidth = Math.Max(w, 100),
            });

            Add(new Column("Included?")
            {
                Gui = (field, context) =>
                {
                    var metaSettings = ds.Settings.GetMetaSettings(field.MetaId);
                    var notReason = ds.Settings.IsFieldIncluded(field);
                    var included = notReason == null;
                    var newValue = GUILayout.Toggle(included,
                        new GUIContent(included ? "Yes" + (metaSettings != null && metaSettings.GetFieldSettings(field.Id) == null ? " (by default)" : "") : "No (" + notReason + ")"),
                        BGStyle.CellToggleLB, context.Options);
                    if (newValue != included)
                    {
                        var fieldSettings = metaSettings.GetFieldSettings(field.Id);
                        fieldSettings.Included = newValue;
                        BGSettingsEditor.FireChange();
                    }

                    if (BGEditorUtility.EventIsRepaint)
                    {
                        GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(),
                            included ? BGPaneDsSOSettingsTable.YesTexture : BGPaneDsSOSettingsTable.NoTexture, new Rect(0, 0, 1, 1));
                    }
                },
                IsDisabled = field =>
                {
                    var metaSettings = ds.Settings.GetMetaSettings(field.MetaId);
                    if (metaSettings == null) return true;
                    var fieldSettings = metaSettings.GetFieldSettings(field.Id);
                    return fieldSettings == null;
                },
                GetWidth = () => 200,
                Tooltip = () => "Is the field is included in code generation?",
            });
            Add(new ColumnString("FormerlySerializedAs",
                field => ds.Settings.GetMetaSettings(field.MetaId)?.GetFieldSettings(field.Id)?.ExName ?? "",
                (field, s) =>
            {
                ds.Settings.GetMetaSettings(field.MetaId).GetFieldSettings(field.Id).ExName = s;
                BGSettingsEditor.FireChange();
            })
            {
                GetWidth = () => 160,
                IsDisabled = field =>
                {
                    var metaSettings = ds.Settings.GetMetaSettings(field.MetaId);
                    return !ds.Settings.IsMetaIncluded(field.MetaId) || metaSettings?.GetFieldSettings(field.Id) == null;
                },
                Tooltip = () => "If value is set, FormerlySerializedAs attribute is added to field declaration",
            });

            Add(new Column("Custom settings")
            {
                Gui = (field, context) =>
                {
                    var metaSettings = ds.Settings.GetMetaSettings(field.MetaId);
                    if (metaSettings == null) GUILayout.Label("No meta settings", BGStyle.CellLB, context.Options);
                    else
                    {
                        var settings = metaSettings.GetFieldSettings(field.Id);
                        if (GUILayout.Button(settings == null ? "Create" : "Remove", settings == null ? BGStyle.CellButtonNoValueLB : BGStyle.CellButtonLB, context.Options))
                        {
                            if (settings == null) metaSettings.EnsureFieldSettings(field.Id);
                            else metaSettings.RemoveFieldIdSettings(field.Id);
                            BGSettingsEditor.FireChange();
                        }
                    }
                },
                IsDisabled = field => !ds.Settings.IsMetaIncluded(field.MetaId) || ds.Settings.GetMetaSettings(field.MetaId) == null,
                GetWidth = () => 130,
                Tooltip = () => "Create/remove custom field settings for this particular field",
            });
        }
    }
}