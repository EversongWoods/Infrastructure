/*
<copyright file="BGAddonMinifySettingsTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGAddonMinifySettingsTable : BGTableView<BGMetaEntity>
    {
        private static Texture2D yesTexture;
        internal static Texture2D YesTexture => BGEditorUtility.Texture1X1(ref yesTexture, () => new Color(0, 1, 0, .1f));
        private static Texture2D noTexture;
        internal static Texture2D NoTexture => BGEditorUtility.Texture1X1(ref noTexture, () => new Color(1, 0, 0, .1f));


        private readonly BGAddonMinify addon;
        private float nameWidth = 150;

        public BGAddonMinifySettingsTable(BGAddonMinify addon) : base(null, null)
        {
            HeightProvider = () => (int)BGRepoWindow.Instance.position.height;
            this.addon = addon;
            Provider = () => BGRepo.I.FindMetas(null);

            Add(new ColumnString("Meta", meta => meta.Name)
            {
                GetWidth = () => nameWidth,
                SetWidth = w => nameWidth = Math.Max(w, 100),
            });

            Add(new Column("Included?")
            {
                Gui = (meta, context) =>
                {
                    var exclusionReason = addon.Settings.GetExclusionReason(meta);
                    string result;
                    if (exclusionReason == null)
                    {
                        result = "Yes";
                        if(meta.System || !string.IsNullOrEmpty(meta.Addon)) result += " (system meta can not be excluded)";
                        else if (addon.Settings.GetMetaSettings(meta.Id) == null) result += " (by default)";
                    }
                    else result = $"No ({exclusionReason})";

                    var included = exclusionReason == null;
                    var newValue = GUILayout.Toggle(included, result, BGStyle.CellToggleLB, context.Options);
                    if (newValue != included) addon.Settings.EnsureMetaSettings(meta.Id).SetIncluded(newValue);

                    if (BGEditorUtility.EventIsRepaint) GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(), included ? YesTexture : NoTexture, new Rect(0, 0, 1, 1));
                },
                IsDisabled = meta =>
                {
                    if(meta.System || !string.IsNullOrEmpty(meta.Addon)) return true;
                    return addon.Settings.GetMetaSettings(meta.Id) == null || (meta.System || !string.IsNullOrEmpty(meta.Addon));
                },
                GetWidth = () => 250,
            });

            Add(new Column("Fields")
            {
                Gui = (meta, context) =>
                {
                    var supported = 0;
                    if (addon.Settings.GetExclusionReason(meta) == null)
                    {
                        meta.ForEachField(field =>
                        {
                            if (addon.Settings.GetExclusionReason(field) == null) supported++;
                        });
                    }

                    var style = supported == meta.CountFields ? BGStyle.CellButtonNoValueLB : BGStyle.CellButtonLB;
                    if (GUILayout.Button(supported + "/" + meta.CountFields + " fields included", style, context.Options))
                    {
                        var fieldsTable = new BGAddonMinifySettingsFieldTable(meta, addon);
                        var metaSettings = addon.Settings.GetMetaSettings(meta.Id);
                        BGPopup.Popup("Fields", 750, 400, popup =>
                        {
                            if (metaSettings == null) GUILayout.Label("Create meta settings to edit data", BGStyle.Attention);
                            else
                            {
                                BGEditorUtility.Toggle(new GUIContent("Fields are excluded by default", "Toggle on to exclude all fields by default"),
                                    metaSettings.FieldsExcludedByDefault, value => metaSettings.SetFieldsExcludedByDefault(value));
                            }

                            fieldsTable.Gui();
                        });
                    }
                },
                GetWidth = () => 150,
            });
            Add(new Column("Custom settings")
            {
                Gui = (meta, context) =>
                {
                    var settings = addon.Settings.GetMetaSettings(meta.Id);
                    if (GUILayout.Button(settings == null ? "Create" : "Remove", BGStyle.CellButtonLB, context.Options))
                    {
                        if (settings == null) addon.Settings.EnsureMetaSettings(meta.Id);
                        else addon.Settings.RemoveMetaSettings(meta.Id);
                        addon.FireChange();
                    }
                },
                GetWidth = () => 100,
                IsDisabled = meta =>
                {
                    if(meta.System || !string.IsNullOrEmpty(meta.Addon)) return true;
                    return false;
                }
            });
        }
    }
}