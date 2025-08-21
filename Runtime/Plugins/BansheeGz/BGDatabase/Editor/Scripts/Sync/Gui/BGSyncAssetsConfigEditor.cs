/*
<copyright file="BGSyncAssetsConfigEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Windows;

namespace Origine.BGDatabase.Editor
{
    public class BGSyncAssetsConfigEditor
    {
        private BGTabbedViewCompact tabView;
        private FieldsTable table;

        public void Gui(BGSyncAssetsConfig config, bool enabled, string path, Action<bool> setter)
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Toggle("Enable", enabled, setter);
                if (BGEditorUtility.Button(new GUIContent("Docs", "Open help page in your browser"), 70)) Application.OpenURL("http://www.Origine.com/BGDatabase/Downloads/EditorExcelImages");
                GUILayout.FlexibleSpace();
            });
            if (!enabled) return;
            if (!string.IsNullOrEmpty(path) && !path.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                BGEditorUtility.HelpBox("Only xlsx files are currently supported", MessageType.Warning);
                return;
            }

            if (tabView == null)
            {
                table = new FieldsTable(config);
                tabView = new BGTabbedViewCompact(new[] { "Default parameters", "Fields" },
                    new BGView[]
                    {
                        new BGView.DefaultView(() =>
                        {
                            var parameters = config.GlobalParameters;
                            BGEditorUtility.EditorToggle("Transfer images", parameters.mode == BGSyncAssetsConfig.BGSyncAssetsModeEnum.Asset, b =>
                            {
                                parameters.mode = b ? BGSyncAssetsConfig.BGSyncAssetsModeEnum.Asset : BGSyncAssetsConfig.BGSyncAssetsModeEnum.Address;
                                BGSettingsEditor.FireChange();
                            });

                            /*BGEditorUtility.EnumPopup(new GUIContent("Transfer mode"), parameters.mode, v =>
                            {
                                parameters.mode = v;
                                BGSettingsEditor.FireChange();
                            });*/

                            if (parameters.mode == BGSyncAssetsConfig.BGSyncAssetsModeEnum.Asset)
                            {
                                BGEditorUtility.TabPanel("Image import",
                                    () =>
                                    {
                                        BGEditorUtility.Toggle("Disable", parameters.disableImport, b =>
                                        {
                                            parameters.disableImport = b;
                                            BGSettingsEditor.FireChange();
                                        });
                                        BGEditorUtility.EnumPopup(new GUIContent("On empty reference"), parameters.onEmptyRef, v =>
                                        {
                                            parameters.onEmptyRef = v;
                                            BGSettingsEditor.FireChange();
                                        });
                                        BGEditorUtility.EnumPopup(new GUIContent("On invalid reference"), parameters.onInvalidRef, v =>
                                        {
                                            parameters.onInvalidRef = v;
                                            BGSettingsEditor.FireChange();
                                        });
                                        BGEditorUtility.Horizontal(() =>
                                        {
                                            BGEditorUtility.TextField("New assets folder",
                                                string.IsNullOrEmpty(parameters.newAssetsFolder) ? "[not selected]" : parameters.newAssetsFolder, s => { });
                                            using (BGUsingEditor.DisableGUI(
                                                       string.IsNullOrEmpty(parameters.newAssetsFolder) || !Directory.Exists(parameters.newAssetsFolder)))
                                            {
                                                if (BGEditorUtility.Button("Ping", 60))
                                                {
                                                    var dir = AssetDatabase.LoadAssetAtPath(parameters.newAssetsFolder, typeof(UnityEngine.Object));
                                                    if (dir != null)
                                                    {
                                                        EditorUtility.FocusProjectWindow();
                                                        AssetDatabase.OpenAsset(dir);
                                                        EditorGUIUtility.PingObject(dir);
                                                    }
                                                }
                                            }

                                            if (BGEditorUtility.Button("Select", 80))
                                            {
                                                BGEditorUtility.OpenFolderInProject("Select folder", Application.dataPath, p =>
                                                {
                                                    if (string.IsNullOrEmpty(p)) return;
                                                    //how to check if path under Resources or Addressables?
                                                    parameters.newAssetsFolder = p;
                                                });
                                            }
                                        });
                                    });
                                BGEditorUtility.TabPanel("Image export",
                                    () =>
                                    {
                                        BGEditorUtility.Toggle("Disable", parameters.disableExport, b =>
                                        {
                                            parameters.disableExport = b;
                                            BGSettingsEditor.FireChange();
                                        });
                                        BGEditorUtility.Toggle("Keep aspect ratio", parameters.keepARatio, b =>
                                        {
                                            parameters.keepARatio = b;
                                            BGSettingsEditor.FireChange();
                                        });
                                    });
                            }
                        }),
                        new BGView.DefaultView(() => table.Gui()),
                    }) { ExpandHeight = true };
            }

            tabView.Gui();
        }

        private class FieldsTable : BGTableView<BGField>
        {
            private float nameWidth = 180;
            private float pathWidth = 180;
            private readonly BGSyncAssetsConfig config;

            public FieldsTable(BGSyncAssetsConfig config) : base(null, null)
            {
                this.config = config;
                var fields = new List<BGField>();
                BGRepo.I.ForEachMeta(meta =>
                {
                    meta.ForEachField(field => fields.Add(field),
                        field => field is BGFieldUnitySprite || field is BGFieldUnityTexture || field is BGFieldUnityTexture2d);
                });
                Provider = () => fields;

                Add(new ColumnString("Name", field => field.FullName)
                {
                    GetWidth = () => nameWidth,
                    SetWidth = f => nameWidth = f,
                    Tooltip = () => "Database field full name (only following fields are supported: texture,texture2d,sprite)"
                });
                Add(new Column("S")
                {
                    Gui = (field, context) =>
                    {
                        var fieldSettings = config.GetFieldSettings(field.Id);
                        var value = fieldSettings == null
                            ? config.GlobalParameters.mode == BGSyncAssetsConfig.BGSyncAssetsModeEnum.Asset
                            : fieldSettings.p.mode == BGSyncAssetsConfig.BGSyncAssetsModeEnum.Asset;

                        GUILayout.Label("", BGStyle.CellLB, context.Options);
                        if (value && BGEditorUtility.EventIsRepaint)
                        {
                            GUI.DrawTextureWithTexCoords(BGEditorUtility.AddPadding(GUILayoutUtility.GetLastRect(), 2),
                                BGBinaryResources.BGSelected.Texture, new Rect(0, 0, 1, 1));
                        }
                    },
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                    IsDisabled = field => true,
                    Tooltip = () => "Final status: If images are transferred instead of addresses"
                });
                Add(new ColumnBool("Transfer images", field =>
                {
                    var fieldSettings = config.GetFieldSettings(field.Id);
                    return fieldSettings != null
                        ? fieldSettings.p.mode == BGSyncAssetsConfig.BGSyncAssetsModeEnum.Asset
                        : config.GlobalParameters.mode == BGSyncAssetsConfig.BGSyncAssetsModeEnum.Asset;
                }, (field, b) =>
                {
                    var fieldSettings = config.GetFieldSettings(field.Id);
                    fieldSettings.p.mode = b ? BGSyncAssetsConfig.BGSyncAssetsModeEnum.Asset : BGSyncAssetsConfig.BGSyncAssetsModeEnum.Address;
                    BGSettingsEditor.FireChange();
                })
                {
                    GetWidth = () => 100,
                    IsDisabled = field => !config.Has(field.Id),
                    Tooltip = () => "Should images be transferred instead of address"
                });
                Add(new Column("DI")
                {
                    Gui = (field, context) =>
                    {
                        if (IsNotAvailable(field, context)) return;
                        var fieldSettings = config.GetFieldSettings(field.Id);
                        var value = fieldSettings != null ? fieldSettings.p.disableImport : config.GlobalParameters.disableImport;
                        var newValue = EditorGUI.Toggle(GUILayoutUtility.GetRect(context.Width, BGEditorUtility.MinRowHeight, BGStyle.CellToggleLB,
                            GUILayout.Width(context.Width)), value, BGStyle.CellToggleLB);
                        if (value != newValue)
                        {
                            fieldSettings.p.disableImport = newValue;
                            BGSettingsEditor.FireChange();
                        }
                    },
                    GetWidth = () => 40,
                    IsDisabled = field => IsDisabled(config, field),
                    Tooltip = () => "Disable image transferring while importing"
                });
                Add(new Column("DE")
                {
                    Gui = (field, context) =>
                    {
                        if (IsNotAvailable(field, context)) return;
                        var fieldSettings = config.GetFieldSettings(field.Id);
                        var value = fieldSettings != null ? fieldSettings.p.disableExport : config.GlobalParameters.disableExport;
                        var newValue = EditorGUI.Toggle(GUILayoutUtility.GetRect(context.Width, BGEditorUtility.MinRowHeight, BGStyle.CellToggleLB,
                            GUILayout.Width(context.Width)), value, BGStyle.CellToggleLB);
                        if (value != newValue)
                        {
                            fieldSettings.p.disableExport = newValue;
                            BGSettingsEditor.FireChange();
                        }
                    },
                    GetWidth = () => 40,
                    IsDisabled = field => IsDisabled(config, field),
                    Tooltip = () => "Disable image transferring while exporting"
                });
                Add(new Column("KAR")
                {
                    Gui = (field, context) =>
                    {
                        if (IsNotAvailable(field, context)) return;
                        var fieldSettings = config.GetFieldSettings(field.Id);
                        var value = fieldSettings != null ? fieldSettings.p.keepARatio : config.GlobalParameters.keepARatio;
                        var newValue = EditorGUI.Toggle(GUILayoutUtility.GetRect(context.Width, BGEditorUtility.MinRowHeight, BGStyle.CellToggleLB,
                            GUILayout.Width(context.Width)), value, BGStyle.CellToggleLB);
                        if (value != newValue)
                        {
                            fieldSettings.p.keepARatio = newValue;
                            BGSettingsEditor.FireChange();
                        }
                    },
                    GetWidth = () => 40,
                    IsDisabled = field => IsDisabled(config, field),
                    Tooltip = () => "Keep image aspect ratio while exporting"
                });

                Add(new Column("On empty ref")
                {
                    Gui = (field, context) =>
                    {
                        if (IsNotAvailable(field, context)) return;
                        var fieldSettings = config.GetFieldSettings(field.Id);
                        var value = fieldSettings == null
                            ? config.GlobalParameters.onEmptyRef
                            : fieldSettings.p.onEmptyRef;

                        var newValue = (BGSyncAssetsConfig.BGSyncAssetsInvalidReferenceEnum)EditorGUILayout.EnumPopup(value, BGStyle.CellPopupLB,
                            context.Options);
                        if (newValue != value)
                        {
                            fieldSettings.p.onEmptyRef = newValue;
                            BGSettingsEditor.FireChange();
                        }
                    },
                    GetWidth = () => 100,
                    IsDisabled = field => IsDisabled(config, field),
                    Tooltip = () => "Empty reference event occurs on importing image from Excel, " +
                                    "if field cell does not have any reference. " +
                                    "There are 2 possible resolutions: 'Skip' means the image will be ignored, " +
                                    "'CreateNew' means that new asset will be created and the path will be changed to this new asset"
                });


                Add(new Column("On invalid ref")
                {
                    Gui = (field, context) =>
                    {
                        if (IsNotAvailable(field, context)) return;
                        var fieldSettings = config.GetFieldSettings(field.Id);
                        var value = fieldSettings == null
                            ? config.GlobalParameters.onInvalidRef
                            : fieldSettings.p.onInvalidRef;

                        var newValue = (BGSyncAssetsConfig.BGSyncAssetsInvalidReferenceEnum)EditorGUILayout.EnumPopup(value, BGStyle.CellPopupLB,
                            context.Options);
                        if (newValue != value)
                        {
                            fieldSettings.p.onInvalidRef = newValue;
                            BGSettingsEditor.FireChange();
                        }
                    },
                    GetWidth = () => 100,
                    IsDisabled = field => IsDisabled(config, field),
                    Tooltip = () => "Invalid reference can occur on importing image from Excel. " +
                                    "For example Unity asset has jpeg type and image in Excel has png type " +
                                    "or reference points to non existent asset" +
                                    "In this case we can not write image from Excel to the referenced Unity asset. " +
                                    "There are 2 possible resolutions: 'Skip' means the image will be ignored, " +
                                    "'CreateNew' means that new asset will be created and the path will be changed to this new asset"
                });

                Add(new Column("New assets folder")
                {
                    Gui = (field, context) =>
                    {
                        if (IsNotAvailable(field, context)) return;
                        var fieldSettings = config.GetFieldSettings(field.Id);
                        var value = fieldSettings == null
                            ? config.GlobalParameters.newAssetsFolder
                            : fieldSettings.p.newAssetsFolder;

                        if (string.IsNullOrEmpty(value)) value = "[not set]";
                        if (!GUILayout.Button(value, BGStyle.CellButtonLB, context.Options)) return;
                        //how to constraint a folder depending on field loader?
                        BGEditorUtility.OpenFolderInProject("Select folder", Application.dataPath, newPath =>
                        {
                            fieldSettings.p.newAssetsFolder = newPath;
                            BGSettingsEditor.FireChange();
                        });
                    },
                    GetWidth = () => pathWidth,
                    SetWidth = w => pathWidth = w,
                    IsDisabled = field => IsDisabled(config, field),
                    Tooltip = () => "Folder under project for new images. For Resources loader it should be under Resources folder," +
                                    " for Addressables loader the folder should be included into Addressables settings"
                });

                Add(new Column("Create/Remove")
                {
                    Gui = (field, context) =>
                    {
                        var hasCustomSettings = config.Has(field.Id);
                        if (!GUILayout.Button(hasCustomSettings ? "Remove" : "Create", hasCustomSettings ? BGStyle.CellButton : BGStyle.CellButtonNoValue,
                                context.Options)) return;
                        if (hasCustomSettings) config.RemoveFieldSettings(field.Id);
                        else
                        {
                            var settings = config.EnsureFieldSettings(field.Id);
                            settings.p.CopyFrom(config.GlobalParameters);
                            BGSettingsEditor.FireChange();
                        }
                    },
                    GetWidth = () => 100,
                    Tooltip = () => "Add/remove custom settings for the field"
                });
            }

            private bool IsNotAvailable(BGField field, BGFieldViewContext context)
            {
                var result = false;
                var fieldSettings = config.GetFieldSettings(field.Id);
                if (fieldSettings != null)
                {
                    if (fieldSettings.p.mode == BGSyncAssetsConfig.BGSyncAssetsModeEnum.Address) result = true;
                }
                else
                {
                    if (config.GlobalParameters.mode == BGSyncAssetsConfig.BGSyncAssetsModeEnum.Address) result = true;
                }

                if (result) GUILayout.Label("N/A", BGStyle.CellLB, context.Options);
                return result;
            }

            private static bool IsDisabled(BGSyncAssetsConfig config, BGField field)
            {
                return !config.Has(field.Id) || config.GetFieldSettings(field.Id).p.mode == BGSyncAssetsConfig.BGSyncAssetsModeEnum.Address;
            }
        }
    }
}