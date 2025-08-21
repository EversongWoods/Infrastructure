/*
<copyright file="BGPaneModding.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneModding : BGAddonPane<BGAddonModding>
    {
        private TreeViewDataProtection tree;

        protected override string Description => "Addon adds support for modding.";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/Modding/";

        public BGPaneModding()
        {
            UseScrollView = false;
        }

        protected override void GuiEnabled(BGAddonModding addon)
        {
            BGEditorUtility.Toggle("In builds only", addon.InBuildsOnly, b => addon.InBuildsOnly = b);

            BGEditorUtility.Toggle("Enable data protection", addon.EnableCellProtection, b =>
            {
                addon.EnableCellProtection = b;
                BGEditorUtility.ExitGui();
            });

            if (addon.EnableCellProtection)
            {
                if (tree == null)
                    tree = new TreeViewDataProtection(addon.RepoProtection, new BGTreeViewMeta.TreeConfig
                    {
                        IncludeFields = true
                    })
                    {
                        HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 5
                    };

                tree.Gui();
            }
        }

        private class TreeViewDataProtection : BGTreeViewMeta
        {
            private readonly BGModdingRepoProtection repoProtection;


            public TreeViewDataProtection(BGModdingRepoProtection repoProtection, TreeConfig config) : base(config)
            {
                this.repoProtection = repoProtection;

                CustomHeader = () =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        //------------------- header
                        GUILayout.Label("Data protection settings", BGStyle.CellHeader);

                        var lastRect = GUILayoutUtility.GetLastRect();
                        if (GUI.Button(new Rect(lastRect) { x = lastRect.x + 5, width = 80, height = 16, y = lastRect.y + 2 }, "Expand All", BGStyle.Button))
                        {
                            foreach (var root in Roots) root.Collapsed = false;
                            GUIUtility.ExitGUI();
                        }

                        if (GUI.Button(new Rect(lastRect) { x = lastRect.x + 90, width = 82, height = 16, y = lastRect.y + 2 }, "Collapse All", BGStyle.Button))
                        {
                            foreach (var root in Roots) root.Collapsed = true;
                            GUIUtility.ExitGUI();
                        }
                    });
                };
            }

            protected override void ItemUi(BGMetaObject obj, GUIStyle guiStyle, bool isCurrent)
            {
                var styleNo = BGStyle.Cell;
                var styleIncluded = BGStyle.CellIncluded;
                var cellToggleStyle = BGStyle.CellToggleLB;

                if (obj is BGMetaEntity meta)
                {
                    //================================== meta
                    var metaSettings = repoProtection.Get(meta.Id);
                    var style = metaSettings != null && metaSettings.ProtectedAny ? styleIncluded : styleNo;

                    GUILayout.Label("Meta [" + meta.DisplayName + "] " + meta.Name, style, GUILayout.ExpandWidth(true), BGEditorUtility.MinRowHeightOption);

                    if (metaSettings != null)
                    {
                        //custom settings
                        FieldToggle(metaSettings.AddDisabled,
                            "Adding disabled",
                            "Turn it on to prevent adding new rows while delta mode is on. This parameter is final and can not be overriden.", b => metaSettings.AddDisabled = b);

                        FieldToggle(metaSettings.DeleteDisabled,
                            "Deleting disabled",
                            "Turn it on to prevent deleting of existing rows while delta mode is on. " +
                            "You can override this setting at row level by marking individual rows as deletable/not deletable", b => metaSettings.DeleteDisabled = b);

                        FieldToggle(metaSettings.EditDisabled,
                            "Editing disabled",
                            "Turn it on to prevent editing of existing rows while delta mode is on. You can override this setting at " +
                            "field/row/cell levels by marking individual fields/rows/cells as editable/non editable", b => metaSettings.EditDisabled = b);


                        if (GUILayout.Button(new GUIContent("Remove", "Remove custom settings for this meta"), BGStyle.CellButton, GUILayout.Width(80), BGEditorUtility.MinRowHeightOption))
                        {
                            repoProtection.Remove(meta.Id);
                            GUIUtility.ExitGUI();
                        }
                    }
                    else
                    {
                        //no settings
                        if (GUILayout.Button(new GUIContent("Add", "Add custom settings for this meta"), BGStyle.CellButton, GUILayout.Width(80), BGEditorUtility.MinRowHeightOption))
                        {
                            repoProtection.Ensure(meta.Id);
                            GUIUtility.ExitGUI();
                        }
                    }
                }
                else
                {
                    //===================================  field
                    var field = (BGField)obj;
                    var metaSettings = repoProtection.Get(field.MetaId);
                    var fieldSetting = metaSettings?.GetFieldEdit(field.Id) ?? BGModdingRepoProtection.FieldSettingEnum.Inherited;

                    var fieldEdit = repoProtection.GetFieldEdit(field.MetaId, field.Id);
                    GUIStyle style;
                    switch (fieldSetting)
                    {
                        case BGModdingRepoProtection.FieldSettingEnum.Inherited:
                            style = metaSettings != null && metaSettings.EditDisabled ? styleIncluded : styleNo;
                            break;
                        case BGModdingRepoProtection.FieldSettingEnum.Enabled:
                        case BGModdingRepoProtection.FieldSettingEnum.EnabledHigh:
                            style = styleNo;
                            break;
                        case BGModdingRepoProtection.FieldSettingEnum.Disabled:
                        case BGModdingRepoProtection.FieldSettingEnum.DisabledHigh:
                            style = styleIncluded;
                            break;
                        default:
                            throw new Exception("This can not be!");
                    }

                    GUILayout.Label("Field: [" + field.DisplayName + "] " + obj.Name, style, GUILayout.ExpandWidth(true), BGEditorUtility.MinRowHeightOption);

                    if (metaSettings == null) GUILayout.Label("[create settings for the meta first]", style, GUILayout.Width(200), BGEditorUtility.MinRowHeightOption);
                    else
                    {
                        FieldToggle(fieldSetting, BGModdingRepoProtection.FieldSettingEnum.Inherited, "Inherited", metaSettings, field.Id, 80);
                        FieldToggle(fieldSetting, BGModdingRepoProtection.FieldSettingEnum.Enabled, "Enabled", metaSettings, field.Id, 80);
                        FieldToggle(fieldSetting, BGModdingRepoProtection.FieldSettingEnum.EnabledHigh, "Enabled (high)", metaSettings, field.Id, 110);
                        FieldToggle(fieldSetting, BGModdingRepoProtection.FieldSettingEnum.Disabled, "Disabled", metaSettings, field.Id, 80);
                        FieldToggle(fieldSetting, BGModdingRepoProtection.FieldSettingEnum.DisabledHigh, "Disabled (high)", metaSettings, field.Id, 110);
                    }
                }
            }


            private static void FieldToggle(bool value, string message, string tooltip, Action<bool> setter)
            {
                var newValue = GUILayout.Toggle(value, new GUIContent(message, tooltip), BGStyle.CellToggleLB, BGEditorUtility.MinRowHeightOption);
                if (newValue != value) setter(newValue);
            }

            private static void FieldToggle(BGModdingRepoProtection.FieldSettingEnum currentValue,
                BGModdingRepoProtection.FieldSettingEnum setting,
                string message,
                BGModdingMetaProtection moddingMetaSettings, BGId fieldId, int width)
            {
                var oldValue = currentValue == setting;
                var newValue = GUILayout.Toggle(oldValue, new GUIContent(message), BGStyle.CellToggleLB, GUILayout.Width(width), BGEditorUtility.MinRowHeightOption);
                if (newValue == oldValue) return;

                BGEditorUtility.ExitOkIf(!newValue, "Select other field's toggles to change this value");
                moddingMetaSettings.SetFieldEdit(fieldId, setting);
            }
        }
    }
}